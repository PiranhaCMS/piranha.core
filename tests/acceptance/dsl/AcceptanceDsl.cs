using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Piranha.Acceptance.Drivers;

namespace Piranha.Acceptance.Dsl
{
    /// <summary>
    /// Layer 2: the internal DSL. Domain vocabulary only; it never imports a
    /// transport, so every call to the SUT goes through a driver.
    /// </summary>
    public sealed class AcceptanceDsl
    {
        private const string CalculateAction = "Piranha.Models.ReadingTime.Calculate";

        private readonly IAcceptanceDriver _driver;
        private readonly IAcceptanceDriver _httpDriver;

        /// <summary>Creates the DSL over a library driver, with the default HTTP driver for the running site.</summary>
        /// <param name="driver">The driver that reaches the core library.</param>
        public AcceptanceDsl(IAcceptanceDriver driver)
            : this(driver, new HttpDriver())
        {
        }

        /// <summary>Creates the DSL over a library driver and a driver for the running site.</summary>
        /// <param name="driver">The driver that reaches the core library.</param>
        /// <param name="httpDriver">The driver that reaches the running site.</param>
        public AcceptanceDsl(IAcceptanceDriver driver, IAcceptanceDriver httpDriver)
        {
            _driver = driver;
            _httpDriver = httpDriver;
        }

        /// <summary>Whether a public type of the SUT assembly resolves (bootstrap smoke).</summary>
        /// <param name="typeName">The full type name.</param>
        /// <returns>True when the type resolves.</returns>
        // AC-000: bootstrap smoke
        public bool ExposesPublicApi(string typeName) => _driver.Fetch(typeName).Ok;

        /// <summary>The reading time, in minutes, of a post whose single text block holds the given number of words.</summary>
        /// <param name="words">The number of words in the post's text block.</param>
        /// <returns>The reading time in whole minutes.</returns>
        // AC-001
        public int ReadingTimeOfPostWithWords(int words) =>
            ReadingTimeOf(new[] { Block(LibraryDriver.TextKind, Words(words)) });

        /// <summary>The reading time, in minutes, of a post that has no blocks.</summary>
        /// <returns>The reading time in whole minutes.</returns>
        // AC-002
        public int ReadingTimeOfPostWithNoBlocks() => ReadingTimeOf(new KeyValuePair<string, string>[0]);

        /// <summary>The reading time, in minutes, of a post whose single HTML block wraps the given number of words in tags and attributes.</summary>
        /// <param name="words">The number of words in the HTML block.</param>
        /// <returns>The reading time in whole minutes.</returns>
        // AC-003
        public int ReadingTimeOfHtmlBlockWithWords(int words) =>
            ReadingTimeOf(new[] { Block(LibraryDriver.HtmlKind, Wrapped(words)) });

        /// <summary>
        /// Opens the first post of the seeded archive and reads the minutes its header shows
        /// beside the published date, with the minutes the helper computes for that post's own text.
        /// </summary>
        /// <returns>The minutes shown (0 when the header shows none) and the minutes expected.</returns>
        // AC-004
        public (int Shown, int Expected) PostPageShowsReadingTime()
        {
            var permalink = Regex.Match(Page("/blog"), "<article>.*?<a href=\"(/blog/[^\"]+)\"", RegexOptions.Singleline);
            if (!permalink.Success)
            {
                throw new InvalidOperationException("The archive lists no post to open");
            }
            var html = Page(permalink.Groups[1].Value);
            var meta = Regex.Match(html, "<p class=\"post-meta\">(.*?)</p>", RegexOptions.Singleline);
            return (MinutesIn(meta.Value), ExpectedMinutesOf(html));
        }

        /// <summary>
        /// Opens the archive and, for every post listed, reads the "N min read" its card shows,
        /// with the minutes the helper computes for the text of that post's own page.
        /// </summary>
        /// <returns>One entry per listed post: the minutes shown (0 when none) and the minutes expected.</returns>
        // AC-005
        public IReadOnlyList<(int Shown, int Expected)> ArchiveShowsReadingTimePerPost()
        {
            var articles = Regex.Split(Page("/blog"), "<article>").Skip(1).ToList();
            return articles.Select(a =>
            {
                var link = Regex.Match(a, "<a href=\"(/blog/[^\"]+)\"");
                if (!link.Success)
                {
                    throw new InvalidOperationException("An archive card links to no post");
                }
                return (MinutesIn(a), ExpectedMinutesOf(Page(link.Groups[1].Value)));
            }).ToList();
        }

        /// <summary>
        /// Seeds an archive as described, then asks the post list endpoint for one page of it.
        /// Paging values left out are not sent, so the endpoint's defaults apply.
        /// </summary>
        /// <param name="archive">The archive to seed.</param>
        /// <param name="index">The zero-based page, or null to leave it out.</param>
        /// <param name="pageSize">The page length, or null to leave it out.</param>
        /// <returns>What the endpoint answered, with the titles of the seeded published posts, newest first.</returns>
        // AC-001
        // AC-002
        // AC-005
        public PostListOutcome PostListPage(ArchiveSpec archive, int? index = null, int? pageSize = null)
        {
            using (var host = HttpDriver.InProcess())
            {
                var published = Seed(host, archive, out var archiveId);
                var query = new List<string>();
                if (index.HasValue)
                {
                    query.Add("index=" + index.Value);
                }
                if (pageSize.HasValue)
                {
                    query.Add("pageSize=" + pageSize.Value);
                }
                var path = "/api/post/list/" + archiveId + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
                var result = host.Fetch(path);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                return new PostListOutcome(status, status == 200 ? ParseEntries(body) : new ListedPost[0], published);
            }
        }

        /// <summary>
        /// Seeds an archive holding one published post with content blocks, lists it,
        /// and reads the fields of the single entry returned.
        /// </summary>
        /// <returns>The status and the one listed entry (null when none was listed).</returns>
        // AC-003
        public (int Status, ListedPost Entry) PostListEntryFields()
        {
            var outcome = PostListPage(new ArchiveSpec(published: 1, drafts: 0, withBlocks: true));
            return (outcome.Status, outcome.Posts.FirstOrDefault());
        }

        /// <summary>The status the post list endpoint answers for an archive id that no archive has.</summary>
        /// <returns>The HTTP status code.</returns>
        // AC-004
        public int PostListStatusForUnknownArchive()
        {
            using (var host = HttpDriver.InProcess())
            {
                return (int)host.Fetch("/api/post/list/" + Guid.NewGuid()).Observation[HttpDriver.StatusKey];
            }
        }

        /// <summary>
        /// The status the post list endpoint answers an existing archive for a caller, under the given access configuration.
        /// </summary>
        /// <param name="anonymousAllowed">Whether the Web API allows anonymous access.</param>
        /// <param name="callerHasPermission">Whether the caller holds the post API permission.</param>
        /// <returns>The status and the number of entries listed.</returns>
        // AC-006
        public (int Status, int Listed) PostListStatusForCaller(bool anonymousAllowed, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(anonymousAllowed, callerHasPermission))
            {
                Seed(host, new ArchiveSpec(published: 2, drafts: 0), out var archiveId);
                var result = host.Fetch("/api/post/list/" + archiveId);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var listed = status == 200 ? ParseEntries((string)result.Observation[HttpDriver.BodyKey]).Count : 0;
                return (status, listed);
            }
        }

        private static IReadOnlyList<string> Seed(HttpDriver host, ArchiveSpec archive, out Guid archiveId)
        {
            archiveId = (Guid)host.Exec(
                HttpDriver.CreateArchiveAction,
                new Dictionary<string, object> { ["title"] = "Archive " + Guid.NewGuid().ToString("N") })
                .Observation["archiveId"];
            var first = new DateTime(2020, 1, 1);
            var published = new List<(string Title, DateTime Date)>();
            for (var i = 1; i <= archive.Published; i++)
            {
                var title = "Published post " + i.ToString("00");
                var date = first.AddDays(i);
                CreatePost(host, archiveId, title, date, archive.WithBlocks);
                published.Add((title, date));
            }
            for (var i = 1; i <= archive.Drafts; i++)
            {
                CreatePost(host, archiveId, "Draft post " + i.ToString("00"), null, archive.WithBlocks);
            }
            return published.OrderByDescending(p => p.Date).Select(p => p.Title).ToList();
        }

        private static void CreatePost(HttpDriver host, Guid archiveId, string title, DateTime? published, bool withBlocks)
        {
            host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = archiveId,
                    ["title"] = title,
                    ["published"] = published,
                    ["blockText"] = withBlocks ? "Some text in a content block" : null
                });
        }

        private static IReadOnlyList<ListedPost> ParseEntries(string json)
        {
            using (var doc = JsonDocument.Parse(json))
            {
                return doc.RootElement.EnumerateArray().Select(e =>
                {
                    var fields = e.EnumerateObject().ToDictionary(p => p.Name.ToLowerInvariant(), p => p.Value);
                    return new ListedPost(
                        fields.TryGetValue("title", out var t) ? t.GetString() : null,
                        fields.TryGetValue("slug", out var s) ? s.GetString() : null,
                        fields.TryGetValue("published", out var d) && d.ValueKind == JsonValueKind.String ? d.GetDateTime() : (DateTime?)null,
                        fields.TryGetValue("blocks", out var blocks) && blocks.ValueKind == JsonValueKind.Array && blocks.GetArrayLength() > 0);
                }).ToList();
            }
        }

        private int ExpectedMinutesOf(string pageHtml)
        {
            var main = Regex.Match(pageHtml, "<main>(.*?)</main>", RegexOptions.Singleline);
            if (!main.Success)
            {
                throw new InvalidOperationException("The post page has no <main> content to count");
            }
            // The post's blocks come first; the comment section after them is not post content.
            var content = main.Groups[1].Value;
            var comments = content.IndexOf("id=\"comments\"", StringComparison.Ordinal);
            if (comments >= 0)
            {
                content = content.Substring(0, comments);
            }
            return ReadingTimeOf(new[] { Block(LibraryDriver.HtmlKind, content) });
        }

        private string Page(string path)
        {
            var result = _httpDriver.Fetch(path);
            if (!result.Ok)
            {
                throw new InvalidOperationException(
                    "Page " + path + " could not be read: " +
                    (result.Observation.TryGetValue("error", out var e) ? e : "HTTP " + result.Observation[HttpDriver.StatusKey]));
            }
            return (string)result.Observation[HttpDriver.BodyKey];
        }

        private static int MinutesIn(string html)
        {
            var m = Regex.Match(html, @"(\d+)\s*min read");
            return m.Success ? int.Parse(m.Groups[1].Value) : 0;
        }

        private int ReadingTimeOf(IEnumerable<KeyValuePair<string, string>> blocks)
        {
            var result = _driver.Exec(
                CalculateAction,
                new Dictionary<string, object> { ["blocks"] = blocks.ToList() });
            if (!result.Ok)
            {
                throw new InvalidOperationException(
                    "Reading time could not be calculated: " + result.Observation["error"]);
            }
            return (int)result.Observation["value"];
        }

        private static KeyValuePair<string, string> Block(string kind, string text) =>
            new KeyValuePair<string, string>(kind, text);

        private static string Words(int count) => string.Join(" ", Enumerable.Repeat("word", count));

        private static string Wrapped(int count) =>
            "<div class=\"intro\">" +
            string.Join(" ", Enumerable.Repeat("<p class=\"lead\" id=\"p\"><b>word</b></p>", count)) +
            "</div>";
    }

    /// <summary>The archive a post list scenario starts from.</summary>
    public sealed class ArchiveSpec
    {
        /// <summary>Creates an archive description.</summary>
        /// <param name="published">How many published posts it holds.</param>
        /// <param name="drafts">How many draft posts it holds.</param>
        /// <param name="withBlocks">Whether every post carries a content block.</param>
        public ArchiveSpec(int published, int drafts = 0, bool withBlocks = false)
        {
            Published = published;
            Drafts = drafts;
            WithBlocks = withBlocks;
        }

        /// <summary>Gets the number of published posts.</summary>
        public int Published { get; }

        /// <summary>Gets the number of draft posts.</summary>
        public int Drafts { get; }

        /// <summary>Gets whether the posts carry content blocks.</summary>
        public bool WithBlocks { get; }
    }

    /// <summary>One entry of a post list response.</summary>
    public sealed class ListedPost
    {
        /// <summary>Creates a listed entry.</summary>
        /// <param name="title">The post title.</param>
        /// <param name="slug">The post slug.</param>
        /// <param name="published">The published date.</param>
        /// <param name="hasBlocks">Whether the entry carries any block content (an empty blocks list is none).</param>
        public ListedPost(string title, string slug, DateTime? published, bool hasBlocks)
        {
            Title = title;
            Slug = slug;
            Published = published;
            HasBlocks = hasBlocks;
        }

        /// <summary>Gets the post title.</summary>
        public string Title { get; }

        /// <summary>Gets the post slug.</summary>
        public string Slug { get; }

        /// <summary>Gets the published date.</summary>
        public DateTime? Published { get; }

        /// <summary>Gets whether the entry carries any block content.</summary>
        public bool HasBlocks { get; }
    }

    /// <summary>What the post list endpoint answered for a seeded archive.</summary>
    public sealed class PostListOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="posts">The entries listed.</param>
        /// <param name="publishedNewestFirst">The titles of the published posts seeded, newest first.</param>
        public PostListOutcome(int status, IReadOnlyList<ListedPost> posts, IReadOnlyList<string> publishedNewestFirst)
        {
            Status = status;
            Posts = posts;
            PublishedNewestFirst = publishedNewestFirst;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the entries listed.</summary>
        public IReadOnlyList<ListedPost> Posts { get; }

        /// <summary>Gets the titles of the seeded published posts, newest first.</summary>
        public IReadOnlyList<string> PublishedNewestFirst { get; }
    }
}
