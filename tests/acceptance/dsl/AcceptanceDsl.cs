using System;
using System.Collections.Generic;
using System.Linq;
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
        /// beside the published date.
        /// </summary>
        /// <returns>The minutes shown, or 0 when the header shows no reading time.</returns>
        // AC-004
        public int PostPageShowsReadingTime()
        {
            var permalink = Regex.Match(Page("/blog"), "<article>.*?<a href=\"(/blog/[^\"]+)\"", RegexOptions.Singleline);
            if (!permalink.Success)
            {
                throw new InvalidOperationException("The archive lists no post to open");
            }
            var meta = Regex.Match(Page(permalink.Groups[1].Value), "<p class=\"post-meta\">(.*?)</p>", RegexOptions.Singleline);
            return MinutesIn(meta.Value);
        }

        /// <summary>Opens the archive and counts its posts and those showing their own reading time.</summary>
        /// <returns>The number of posts listed and the number showing "N min read".</returns>
        // AC-005
        public (int Posts, int WithReadingTime) ArchiveShowsReadingTimePerPost()
        {
            var articles = Regex.Split(Page("/blog"), "<article>").Skip(1).ToList();
            return (articles.Count, articles.Count(a => MinutesIn(a) > 0));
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
}
