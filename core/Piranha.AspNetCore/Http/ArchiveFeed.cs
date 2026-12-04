/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.Globalization;
using System.Xml.Linq;
using Piranha.Models;

namespace Piranha.AspNetCore.Http;

/// <summary>
/// Pure builder that turns a blog archive and its posts into an RSS 2.0 document.
/// </summary>
public static class ArchiveFeed
{
    /// <summary>
    /// The maximum number of items a feed is expected to carry.
    /// Callers are responsible for limiting the posts they pass in.
    /// </summary>
    public const int MaxItems = 20;

    /// <summary>
    /// The HTTP content type of the generated feed.
    /// </summary>
    public const string ContentType = "application/rss+xml; charset=utf-8";

    private const string RssVersion = "2.0";
    private const string PubDateFormat = "ddd, dd MMM yyyy HH:mm:ss";
    private const string OffsetFormat = "hhmm";

    /// <summary>
    /// Builds the RSS document for the given archive.
    /// </summary>
    /// <param name="archive">The blog archive page</param>
    /// <param name="posts">The posts to list as items, in the order they should appear</param>
    /// <param name="baseUrl">The absolute site url, optionally including a site prefix</param>
    /// <returns>The RSS document</returns>
    public static XDocument Build(PageBase archive, IEnumerable<PostInfo> posts, string baseUrl)
    {
        var channel = new XElement("channel",
            new XElement("title", archive.Title),
            new XElement("link", Absolute(baseUrl, archive.Permalink)),
            new XElement("description", string.IsNullOrWhiteSpace(archive.Excerpt) ? archive.Title : archive.Excerpt));

        foreach (var post in posts ?? Enumerable.Empty<PostInfo>())
        {
            channel.Add(BuildItem(post, baseUrl));
        }

        return new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("rss", new XAttribute("version", RssVersion), channel));
    }

    private static XElement BuildItem(PostInfo post, string baseUrl)
    {
        var link = Absolute(baseUrl, post.Permalink);
        var item = new XElement("item",
            new XElement("title", post.Title),
            new XElement("link", link),
            new XElement("guid", new XAttribute("isPermaLink", "true"), link),
            new XElement("description", post.Excerpt ?? string.Empty),
            new XElement("pubDate", FormatDate(post.Published ?? post.Created)));

        if (!string.IsNullOrWhiteSpace(post.Category?.Title))
        {
            item.Add(new XElement("category", post.Category.Title));
        }
        return item;
    }

    private static string Absolute(string baseUrl, string permalink)
    {
        if (Uri.TryCreate(permalink, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return permalink;
        }
        return (baseUrl ?? string.Empty).TrimEnd('/') + "/" + (permalink ?? string.Empty).TrimStart('/');
    }

    private static string FormatDate(DateTime date)
    {
        var value = new DateTimeOffset(date);
        var offset = value.Offset;
        return value.ToString(PubDateFormat, CultureInfo.InvariantCulture)
            + " " + (offset < TimeSpan.Zero ? "-" : "+")
            + offset.ToString(OffsetFormat, CultureInfo.InvariantCulture);
    }
}
