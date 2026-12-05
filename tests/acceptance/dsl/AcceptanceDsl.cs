using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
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

        /// <summary>
        /// Seeds an archive as described, served at the given address, then requests its feed at <c>&lt;archive-url&gt;/rss</c>.
        /// </summary>
        /// <param name="archive">The archive to seed.</param>
        /// <param name="baseAddress">The scheme and host the site is served at, e.g. https://example.org.</param>
        /// <returns>What the feed address answered, with the archive it belongs to.</returns>
        // AC-001
        // AC-005
        // AC-007
        public FeedOutcome ArchiveFeed(ArchiveSpec archive, string baseAddress = WebApiTestHost.DefaultBaseAddress)
        {
            using (var host = HttpDriver.InProcess(siteRouting: true, baseAddress: baseAddress))
            {
                var seeded = SeedArchive(host, archive, "feed-" + Guid.NewGuid().ToString("N"));
                var result = host.Fetch(seeded.Permalink + "/rss");
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                var contentType = result.Observation.TryGetValue(HttpDriver.ContentTypeKey, out var c) ? (string)c : null;
                return new FeedOutcome(status, contentType, ParseXml(body), baseAddress.TrimEnd('/') + seeded.Permalink, seeded);
            }
        }

        /// <summary>Seeds an archive as described and reads the items of its feed.</summary>
        /// <param name="archive">The archive to seed.</param>
        /// <returns>The status and the feed items, with the titles of the seeded published posts, newest first.</returns>
        // AC-002
        // AC-003
        // AC-004
        public FeedItemsOutcome ArchiveFeedItems(ArchiveSpec archive)
        {
            var feed = ArchiveFeed(archive);
            return new FeedItemsOutcome(feed.Status, feed.Items, feed.Archive, feed.ArchiveUrl);
        }

        /// <summary>Seeds an archive with a published post and requests its /rss address while the site's feed routing is switched off.</summary>
        /// <returns>What the address answered; routing was echoed, so the target shows where the request went instead.</returns>
        // AC-001
        public RoutedOutcome ArchiveRssWithFeedRoutingOff()
        {
            using (var host = HttpDriver.InProcess(
                siteRouting: true,
                routingOptions: o => o.UseFeedRouting = false,
                echoRoutedRequest: true))
            {
                var seeded = SeedArchive(host, new ArchiveSpec(published: 1), "feed-off-" + Guid.NewGuid().ToString("N"));
                return Request(host, seeded.Permalink + "/rss", seeded.Id, null);
            }
        }

        /// <summary>Seeds an archive holding a published post whose slug is rss and requests the /rss address.</summary>
        /// <returns>What the address answered, with the id of the post named rss.</returns>
        // AC-001
        public RoutedOutcome ArchiveRssAddressOfPostNamedRss()
        {
            using (var host = HttpDriver.InProcess(siteRouting: true, echoRoutedRequest: true))
            {
                var seeded = SeedArchive(host, new ArchiveSpec(published: 1), "post-rss-" + Guid.NewGuid().ToString("N"));
                var created = host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = seeded.Id,
                        ["title"] = "A post named rss",
                        ["published"] = new DateTime(2021, 1, 1, 12, 0, 0),
                        ["slug"] = "rss"
                    }).Observation;
                return Request(host, seeded.Permalink + "/rss", seeded.Id, (Guid)created["postId"]);
            }
        }

        /// <summary>Seeds an archive that is not published, with a published post, and requests its /rss address as a draft preview.</summary>
        /// <returns>What the address answered, with the seeded archive.</returns>
        // AC-001
        public FeedOutcome UnpublishedArchiveFeedAsDraft()
        {
            return RestrictedArchiveFeed(published: false, permission: null, query: "?draft=true");
        }

        /// <summary>Seeds a published archive that requires a permission, with a published post, and requests its /rss address anonymously.</summary>
        /// <returns>What the address answered, with the seeded archive.</returns>
        // AC-001
        public FeedOutcome PermissionRestrictedArchiveFeed()
        {
            return RestrictedArchiveFeed(published: true, permission: WebApiTestHost.MembersPermission, query: "");
        }

        /// <summary>
        /// Seeds an archive as described and requests <c>&lt;archive-url&gt;/&lt;relativePath&gt;</c> on the site-routing host,
        /// which echoes the path and query the request was routed to.
        /// </summary>
        /// <param name="archive">The archive to seed.</param>
        /// <param name="relativePath">The path below the archive url, e.g. no-such-post or 2024/3/category/travel; empty for the archive itself.</param>
        /// <returns>The status (404 when routing left the request unrouted) and the echoed route.</returns>
        // AC-001
        // AC-002
        // AC-003
        // AC-004
        public RoutedOutcome ArchiveRequestAnswer(ArchiveSpec archive, string relativePath)
        {
            using (var host = HttpDriver.InProcess(siteRouting: true, echoRoutedRequest: true))
            {
                var seeded = SeedArchive(host, archive, "unknown-" + Guid.NewGuid().ToString("N"));
                var target = seeded.Permalink + (string.IsNullOrEmpty(relativePath) ? string.Empty : "/" + relativePath);
                return Request(host, target, seeded.Id, null);
            }
        }

        private FeedOutcome RestrictedArchiveFeed(bool published, string permission, string query)
        {
            using (var host = HttpDriver.InProcess(siteRouting: true))
            {
                var parameters = new Dictionary<string, object>
                {
                    ["title"] = "Archive " + Guid.NewGuid().ToString("N"),
                    ["slug"] = "restricted-" + Guid.NewGuid().ToString("N"),
                    ["published"] = published,
                    ["permission"] = permission
                };
                var created = host.Exec(HttpDriver.CreateArchiveAction, parameters).Observation;
                var archiveId = (Guid)created["archiveId"];
                var permalink = (string)created["archivePermalink"];
                host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = archiveId,
                        ["title"] = "Restricted post " + Guid.NewGuid().ToString("N"),
                        ["published"] = new DateTime(2021, 1, 1, 12, 0, 0)
                    });
                var seeded = new SeededArchive(archiveId, (string)parameters["title"], permalink, new List<(string Title, DateTime Date)>());
                var result = host.Fetch(permalink + "/rss" + query);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                var contentType = result.Observation.TryGetValue(HttpDriver.ContentTypeKey, out var c) ? (string)c : null;
                return new FeedOutcome(status, contentType, ParseXml(body), WebApiTestHost.DefaultBaseAddress + permalink, seeded, body);
            }
        }

        private static RoutedOutcome Request(HttpDriver host, string target, Guid archiveId, Guid? postId)
        {
            var result = host.Fetch(target);
            var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
            var contentType = result.Observation.TryGetValue(HttpDriver.ContentTypeKey, out var c) ? (string)c : null;
            return new RoutedOutcome(
                (int)result.Observation[HttpDriver.StatusKey], contentType, body, ParseXml(body), archiveId, postId);
        }

        /// <summary>Opens the RazorWeb blog archive page and reads the address of the RSS feed its head advertises.</summary>
        /// <returns>The href of the head link of type application/rss+xml, or null when the head has none.</returns>
        // AC-006
        public string ArchiveAdvertisesFeed()
        {
            var head = Regex.Match(Page("/blog"), "<head\\b.*?</head>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            foreach (Match link in Regex.Matches(head.Value, "<link\\b[^>]*>", RegexOptions.IgnoreCase))
            {
                if (Regex.IsMatch(link.Value, "type\\s*=\\s*[\"']application/rss\\+xml[\"']", RegexOptions.IgnoreCase))
                {
                    var href = Regex.Match(link.Value, "href\\s*=\\s*[\"']([^\"']*)[\"']", RegexOptions.IgnoreCase);
                    return href.Success ? href.Groups[1].Value : string.Empty;
                }
            }
            return null;
        }

        private static XDocument ParseXml(string body)
        {
            try
            {
                return XDocument.Parse(body);
            }
            catch (XmlException)
            {
                return null;
            }
        }

        private static IReadOnlyList<string> Seed(HttpDriver host, ArchiveSpec archive, out Guid archiveId)
        {
            var seeded = SeedArchive(host, archive, null);
            archiveId = seeded.Id;
            return seeded.PublishedNewestFirst;
        }

        private static SeededArchive SeedArchive(HttpDriver host, ArchiveSpec archive, string slug)
        {
            var title = "Archive " + Guid.NewGuid().ToString("N");
            var parameters = new Dictionary<string, object> { ["title"] = title };
            if (slug != null)
            {
                parameters["slug"] = slug;
            }
            var created = host.Exec(HttpDriver.CreateArchiveAction, parameters).Observation;
            var archiveId = (Guid)created["archiveId"];
            var first = new DateTime(2020, 1, 1, 12, 0, 0);
            var published = new List<(string Title, DateTime Date)>();
            for (var i = 1; i <= archive.Published; i++)
            {
                var postTitle = "Published post " + i.ToString("00");
                var date = first.AddDays(i);
                CreatePost(host, archiveId, postTitle, date, archive, i == 1 ? archive.PostSlug : null);
                published.Add((postTitle, date));
            }
            for (var i = 1; i <= archive.Drafts; i++)
            {
                CreatePost(host, archiveId, "Draft post " + i.ToString("00"), null, archive);
            }
            for (var i = 1; i <= archive.FutureDated; i++)
            {
                CreatePost(host, archiveId, "Future post " + i.ToString("00"), WebApiTestHost.FarFuture.AddDays(i), archive);
            }
            return new SeededArchive(
                archiveId,
                title,
                (string)created["archivePermalink"],
                published.OrderByDescending(p => p.Date).Select(p => (p.Title, p.Date)).ToList());
        }

        private static void CreatePost(HttpDriver host, Guid archiveId, string title, DateTime? published, ArchiveSpec archive, string slug = null)
        {
            host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = archiveId,
                    ["title"] = title,
                    ["published"] = published,
                    ["blockText"] = archive.WithBlocks ? "Some text in a content block" : null,
                    ["excerpt"] = archive.Excerpt,
                    ["category"] = archive.Category,
                    ["slug"] = slug,
                    ["tags"] = archive.Tag == null ? null : new[] { archive.Tag }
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
        /// <param name="futureDated">How many posts it holds that are published with a date still to come.</param>
        /// <param name="excerpt">The excerpt every post carries, or null for none.</param>
        /// <param name="category">The category every post is filed under, or null for the default.</param>
        /// <param name="tag">The tag every post carries, or null for none.</param>
        /// <param name="postSlug">The slug of the first published post, or null to derive it from its title.</param>
        public ArchiveSpec(
            int published,
            int drafts = 0,
            bool withBlocks = false,
            int futureDated = 0,
            string excerpt = null,
            string category = null,
            string tag = null,
            string postSlug = null)
        {
            Published = published;
            Drafts = drafts;
            WithBlocks = withBlocks;
            FutureDated = futureDated;
            Excerpt = excerpt;
            Category = category;
            Tag = tag;
            PostSlug = postSlug;
        }

        /// <summary>Gets the number of published posts.</summary>
        public int Published { get; }

        /// <summary>Gets the number of draft posts.</summary>
        public int Drafts { get; }

        /// <summary>Gets whether the posts carry content blocks.</summary>
        public bool WithBlocks { get; }

        /// <summary>Gets the number of posts dated in the future.</summary>
        public int FutureDated { get; }

        /// <summary>Gets the excerpt every post carries, or null for none.</summary>
        public string Excerpt { get; }

        /// <summary>Gets the category every post is filed under, or null for the default.</summary>
        public string Category { get; }

        /// <summary>Gets the tag every post carries, or null for none.</summary>
        public string Tag { get; }

        /// <summary>Gets the slug of the first published post, or null to derive it from its title.</summary>
        public string PostSlug { get; }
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

    /// <summary>An archive the feed scenarios seeded.</summary>
    public sealed class SeededArchive
    {
        /// <summary>Creates a seeded archive.</summary>
        /// <param name="id">The archive id.</param>
        /// <param name="title">The archive title.</param>
        /// <param name="permalink">The site-relative address of the archive, e.g. /feed-abc.</param>
        /// <param name="published">The seeded published posts (title and date), newest first.</param>
        public SeededArchive(Guid id, string title, string permalink, IReadOnlyList<(string Title, DateTime Date)> published)
        {
            Id = id;
            Title = title;
            Permalink = permalink;
            Published = published;
        }

        /// <summary>Gets the archive id.</summary>
        public Guid Id { get; }

        /// <summary>Gets the archive title.</summary>
        public string Title { get; }

        /// <summary>Gets the site-relative address of the archive.</summary>
        public string Permalink { get; }

        /// <summary>Gets the seeded published posts (title and date), newest first.</summary>
        public IReadOnlyList<(string Title, DateTime Date)> Published { get; }

        /// <summary>Gets the titles of the seeded published posts, newest first.</summary>
        public IReadOnlyList<string> PublishedNewestFirst => Published.Select(p => p.Title).ToList();

        /// <summary>Gets the site-relative address a post of this archive is expected at, derived from its title (e.g. /feed-abc/published-post-01).</summary>
        /// <param name="postTitle">The title of a seeded post.</param>
        /// <returns>The site-relative permalink.</returns>
        public string PostPermalink(string postTitle) => Permalink + "/" + postTitle.ToLowerInvariant().Replace(' ', '-');
    }

    /// <summary>One item of an RSS feed.</summary>
    public sealed class FeedItem
    {
        /// <summary>Creates a feed item.</summary>
        /// <param name="title">The item title.</param>
        /// <param name="link">The item link.</param>
        /// <param name="description">The item description.</param>
        /// <param name="published">The item publish date, or null when absent or unreadable.</param>
        /// <param name="category">The item category.</param>
        public FeedItem(string title, string link, string description, DateTimeOffset? published, string category)
        {
            Title = title;
            Link = link;
            Description = description;
            Published = published;
            Category = category;
        }

        /// <summary>Gets the item title.</summary>
        public string Title { get; }

        /// <summary>Gets the item link.</summary>
        public string Link { get; }

        /// <summary>Gets the item description.</summary>
        public string Description { get; }

        /// <summary>Gets the item publish date.</summary>
        public DateTimeOffset? Published { get; }

        /// <summary>Gets the item category.</summary>
        public string Category { get; }
    }

    /// <summary>What an archive's /rss address answered when the route taken is echoed.</summary>
    public sealed class RoutedOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="contentType">The response media type, or null.</param>
        /// <param name="body">The response body.</param>
        /// <param name="document">The body parsed as XML, or null when it is not XML.</param>
        /// <param name="archiveId">The archive that was requested.</param>
        /// <param name="postId">The post named rss, or null.</param>
        public RoutedOutcome(int status, string contentType, string body, XDocument document, Guid archiveId, Guid? postId)
        {
            Status = status;
            ContentType = contentType;
            Body = body;
            Document = document;
            ArchiveId = archiveId;
            PostId = postId;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the response media type, or null.</summary>
        public string ContentType { get; }

        /// <summary>Gets the response body: the routed path and query when the request was not answered as a feed.</summary>
        public string Body { get; }

        /// <summary>Gets the body parsed as XML, or null when it is not XML.</summary>
        public XDocument Document { get; }

        /// <summary>Gets the archive that was requested.</summary>
        public Guid ArchiveId { get; }

        /// <summary>Gets the post named rss, or null.</summary>
        public Guid? PostId { get; }

        /// <summary>Gets whether the response is an RSS feed (RSS media type or an rss document).</summary>
        public bool IsFeed =>
            string.Equals(ContentType, "application/rss+xml", StringComparison.OrdinalIgnoreCase)
            || string.Equals(Document?.Root?.Name.LocalName, "rss", StringComparison.Ordinal);

        /// <summary>Gets the routed query parameters (empty when the echo carries none).</summary>
        public IReadOnlyDictionary<string, string> Query
        {
            get
            {
                var at = Body.IndexOf('?');
                return at < 0
                    ? new Dictionary<string, string>()
                    : Body.Substring(at + 1).Split('&', StringSplitOptions.RemoveEmptyEntries)
                        .Select(p => p.Split('=', 2))
                        .GroupBy(p => p[0])
                        .ToDictionary(g => g.Key, g => g.Last().Length > 1 ? g.Last()[1] : string.Empty);
            }
        }

        /// <summary>Gets whether the request was routed as the archive page itself.</summary>
        public bool RoutedAsArchive => Body.StartsWith("/archive?id=" + ArchiveId, StringComparison.Ordinal);

        /// <summary>Gets whether the request was routed as the post named rss.</summary>
        public bool RoutedAsPost => PostId.HasValue && Body.StartsWith("/post?id=" + PostId.Value, StringComparison.Ordinal);
    }

    /// <summary>What an archive's feed address answered.</summary>
    public sealed class FeedOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="contentType">The response media type, or null.</param>
        /// <param name="document">The body parsed as XML, or null when it is not XML.</param>
        /// <param name="archiveUrl">The absolute address of the archive.</param>
        /// <param name="archive">The archive that was seeded.</param>
        /// <param name="body">The raw response body, or null.</param>
        public FeedOutcome(int status, string contentType, XDocument document, string archiveUrl, SeededArchive archive, string body = null)
        {
            Body = body ?? string.Empty;
            Status = status;
            ContentType = contentType;
            Document = document;
            ArchiveUrl = archiveUrl;
            Archive = archive;
        }

        /// <summary>Gets the raw response body.</summary>
        public string Body { get; }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the response media type, or null.</summary>
        public string ContentType { get; }

        /// <summary>Gets the body parsed as XML, or null when it is not XML.</summary>
        public XDocument Document { get; }

        /// <summary>Gets the absolute address of the archive the feed belongs to.</summary>
        public string ArchiveUrl { get; }

        /// <summary>Gets the archive that was seeded.</summary>
        public SeededArchive Archive { get; }

        /// <summary>Gets whether the document is an RSS 2.0 document (an rss root, version 2.0, holding a channel).</summary>
        public bool IsRss2 =>
            Document?.Root != null &&
            Document.Root.Name.LocalName == "rss" &&
            (string)Document.Root.Attribute("version") == "2.0" &&
            Channel != null;

        /// <summary>Gets the channel element, or null.</summary>
        public XElement Channel => Document?.Root?.Element("channel");

        /// <summary>Gets the channel title, or null.</summary>
        public string ChannelTitle => (string)Channel?.Element("title");

        /// <summary>Gets the channel link, or null.</summary>
        public string ChannelLink => (string)Channel?.Element("link");

        /// <summary>Gets the items of the feed in document order.</summary>
        public IReadOnlyList<FeedItem> Items =>
            Channel == null
                ? new FeedItem[0]
                : Channel.Elements("item").Select(i => new FeedItem(
                    (string)i.Element("title"),
                    (string)i.Element("link"),
                    (string)i.Element("description"),
                    DateTimeOffset.TryParse((string)i.Element("pubDate"), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d) ? d : (DateTimeOffset?)null,
                    (string)i.Element("category"))).ToList();

        /// <summary>Gets every link the feed holds: the channel link, the item links and any link element's href.</summary>
        public IReadOnlyList<string> AllLinks =>
            Document == null
                ? new string[0]
                : Document.Descendants()
                    .Where(e => e.Name.LocalName == "link")
                    .Select(e => (string)e.Attribute("href") ?? e.Value)
                    .ToList();
    }

    /// <summary>The items an archive's feed listed.</summary>
    public sealed class FeedItemsOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="items">The items listed, in feed order.</param>
        /// <param name="archive">The archive that was seeded.</param>
        /// <param name="archiveUrl">The absolute address of the archive.</param>
        public FeedItemsOutcome(int status, IReadOnlyList<FeedItem> items, SeededArchive archive, string archiveUrl)
        {
            ArchiveUrl = archiveUrl;
            Status = status;
            Items = items;
            Archive = archive;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the items listed, in feed order.</summary>
        public IReadOnlyList<FeedItem> Items { get; }

        /// <summary>Gets the archive that was seeded.</summary>
        public SeededArchive Archive { get; }

        /// <summary>Gets the absolute address of the archive.</summary>
        public string ArchiveUrl { get; }

        /// <summary>Gets the titles of the seeded published posts, newest first.</summary>
        public IReadOnlyList<string> PublishedNewestFirst => Archive.PublishedNewestFirst;

        /// <summary>Gets the absolute address a seeded post is expected at.</summary>
        /// <param name="postTitle">The title of a seeded post.</param>
        /// <returns>The absolute permalink.</returns>
        public string PostUrl(string postTitle) =>
            ArchiveUrl.Substring(0, ArchiveUrl.Length - Archive.Permalink.Length) + Archive.PostPermalink(postTitle);
    }
}
