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
using Piranha.AspNetCore.Http;
using Piranha.Models;
using Xunit;

namespace Piranha.Tests.AspNetCore;

/// <summary>
/// Unit tests for the pure archive feed builder. No database is used.
/// </summary>
public class ArchiveFeedTests
{
    private const string BaseUrl = "https://example.com";

    private static PageInfo Archive(string permalink = "/blog", string excerpt = "About the blog") => new PageInfo
    {
        Title = "Blog",
        Permalink = permalink,
        Excerpt = excerpt
    };

    private static PostInfo Post(string permalink = "/blog/first", string excerpt = "Summary", string category = "News") => new PostInfo
    {
        Title = "First post",
        Permalink = permalink,
        Excerpt = excerpt,
        Published = new DateTime(2024, 3, 5, 14, 30, 9, DateTimeKind.Utc),
        Category = category == null ? null : new Taxonomy { Title = category }
    };

    private static XElement Channel(XDocument doc) => doc.Root.Element("channel");

    private static XElement Item(XDocument doc) => Channel(doc).Element("item");

    [Fact]
    public void Channel_Has_Required_Elements()
    {
        var doc = ArchiveFeed.Build(Archive(), new PostInfo[0], BaseUrl);

        Assert.Equal("rss", doc.Root.Name.LocalName);
        Assert.Equal("2.0", (string)doc.Root.Attribute("version"));
        Assert.Equal("Blog", (string)Channel(doc).Element("title"));
        Assert.Equal("https://example.com/blog", (string)Channel(doc).Element("link"));
        Assert.Equal("About the blog", (string)Channel(doc).Element("description"));
    }

    [Fact]
    public void Channel_Description_Falls_Back_To_Title()
    {
        var doc = ArchiveFeed.Build(Archive(excerpt: null), new PostInfo[0], BaseUrl);

        Assert.Equal("Blog", (string)Channel(doc).Element("description"));
    }

    [Fact]
    public void Empty_Posts_Gives_Valid_Feed_Without_Items()
    {
        var doc = ArchiveFeed.Build(Archive(), new PostInfo[0], BaseUrl);

        Assert.NotNull(Channel(doc));
        Assert.Empty(Channel(doc).Elements("item"));
    }

    [Fact]
    public void Item_Has_Expected_Fields()
    {
        var doc = ArchiveFeed.Build(Archive(), new[] { Post() }, BaseUrl);
        var item = Item(doc);

        Assert.Equal("First post", (string)item.Element("title"));
        Assert.Equal("https://example.com/blog/first", (string)item.Element("link"));
        Assert.Equal("https://example.com/blog/first", (string)item.Element("guid"));
        Assert.Equal("true", (string)item.Element("guid").Attribute("isPermaLink"));
        Assert.Equal("Summary", (string)item.Element("description"));
        Assert.Equal("News", (string)item.Element("category"));
    }

    [Fact]
    public void Empty_Excerpt_Gives_Empty_Description_And_Keeps_Item()
    {
        var doc = ArchiveFeed.Build(Archive(), new[] { Post(excerpt: null) }, BaseUrl);

        var description = Item(doc).Element("description");
        Assert.NotNull(description);
        Assert.Equal("", description.Value);
    }

    [Fact]
    public void No_Category_Omits_Category_Element()
    {
        var doc = ArchiveFeed.Build(Archive(), new[] { Post(category: null) }, BaseUrl);

        Assert.Null(Item(doc).Element("category"));
    }

    [Fact]
    public void Links_Include_Site_Prefix_When_In_BaseUrl()
    {
        var doc = ArchiveFeed.Build(Archive(), new[] { Post() }, "https://example.com/site");

        Assert.Equal("https://example.com/site/blog", (string)Channel(doc).Element("link"));
        Assert.Equal("https://example.com/site/blog/first", (string)Item(doc).Element("link"));
    }

    [Fact]
    public void Links_Without_Site_Prefix_Do_Not_Get_Double_Slash()
    {
        var doc = ArchiveFeed.Build(Archive(), new[] { Post() }, "https://example.com/");

        Assert.Equal("https://example.com/blog/first", (string)Item(doc).Element("link"));
    }

    [Fact]
    public void Absolute_Permalink_Is_Kept()
    {
        var doc = ArchiveFeed.Build(
            Archive("https://other.example.org/blog"),
            new[] { Post("https://other.example.org/blog/first") },
            BaseUrl);

        Assert.Equal("https://other.example.org/blog", (string)Channel(doc).Element("link"));
        Assert.Equal("https://other.example.org/blog/first", (string)Item(doc).Element("link"));
        Assert.Equal("https://other.example.org/blog/first", (string)Item(doc).Element("guid"));
    }

    [Fact]
    public void PubDate_Is_Rfc822_With_Utc_Offset()
    {
        var doc = ArchiveFeed.Build(Archive(), new[] { Post() }, BaseUrl);

        Assert.Equal("Tue, 05 Mar 2024 14:30:09 +0000", (string)Item(doc).Element("pubDate"));
    }

    [Fact]
    public void PubDate_Uses_Local_Offset_Without_Colon()
    {
        var published = new DateTime(2024, 7, 1, 8, 0, 0, DateTimeKind.Local);
        var post = Post();
        post.Published = published;

        var doc = ArchiveFeed.Build(Archive(), new[] { post }, BaseUrl);

        var offset = new DateTimeOffset(published).Offset;
        var expected = published.ToString("ddd, dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture)
            + " " + (offset < TimeSpan.Zero ? "-" : "+") + offset.ToString("hhmm", CultureInfo.InvariantCulture);
        Assert.Equal(expected, (string)Item(doc).Element("pubDate"));
    }

    [Fact]
    public void PubDate_Ignores_Current_Culture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            var doc = ArchiveFeed.Build(Archive(), new[] { Post() }, BaseUrl);

            Assert.Equal("Tue, 05 Mar 2024 14:30:09 +0000", (string)Item(doc).Element("pubDate"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
