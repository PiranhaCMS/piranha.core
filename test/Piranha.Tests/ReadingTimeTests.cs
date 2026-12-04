/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Piranha.Extend;
using Piranha.Extend.Blocks;
using Piranha.Extend.Fields;
using Piranha.Models;
using Xunit;

namespace Piranha.Tests;

public class ReadingTimeTests
{
    private static string Words(int count) => string.Join(" ", Enumerable.Repeat("word", count));

    private static TextBlock Text(string body) => new TextBlock { Body = body };

    private static HtmlBlock Html(string body) => new HtmlBlock { Body = body };

    private static int Minutes(params Block[] blocks) => ReadingTime.Calculate(blocks);

    [Fact]
    public void PostWithNoBlocksTakesOneMinute()
    {
        Assert.Equal(1, Minutes());
    }

    [Fact]
    public void NullBlockListTakesOneMinute()
    {
        Assert.Equal(1, ReadingTime.Calculate((IEnumerable<Block>)null));
    }

    [Fact]
    public void NullBlocksAndNullBodiesCountAsNoWords()
    {
        Assert.Equal(1, Minutes(null, new TextBlock(), new HtmlBlock(), Text(null)));
    }

    [Fact]
    public void ExactlyTwoHundredWordsTakeOneMinute()
    {
        Assert.Equal(1, Minutes(Text(Words(200))));
    }

    [Fact]
    public void TwoHundredAndOneWordsTakeTwoMinutes()
    {
        Assert.Equal(2, Minutes(Text(Words(201))));
    }

    [Fact]
    public void FourHundredAndOneWordsTakeThreeMinutes()
    {
        Assert.Equal(3, Minutes(Text(Words(401))));
    }

    [Fact]
    public void WordsOfSeveralBlocksAreAdded()
    {
        Assert.Equal(2, Minutes(Text(Words(100)), Html(Words(101))));
    }

    [Fact]
    public void TagsAndAttributesDoNotCountAsWords()
    {
        var wrapped = "<div class=\"intro\">" +
            string.Join(" ", Enumerable.Repeat("<p class=\"lead\" id=\"p\"><b>word</b></p>", 200)) + "</div>";

        Assert.Equal(Minutes(Text(Words(200))), Minutes(Html(wrapped)));
        Assert.Equal(1, Minutes(Html(wrapped)));
    }

    [Fact]
    public void AdjacentTagsWithoutSpacesSeparateWords()
    {
        // "a</p><p>b" is two words, so 201 such pairs are 402 words.
        var html = string.Concat(Enumerable.Repeat("<p>a</p><p>b</p>", 201));

        Assert.Equal(3, Minutes(Html(html)));
    }

    [Fact]
    public void NonBreakingSpaceSeparatesWords()
    {
        var html = string.Join("&nbsp;", Enumerable.Repeat("word", 201));

        Assert.Equal(2, Minutes(Html(html)));
    }

    [Fact]
    public void BlocksNestedInAGroupAreCounted()
    {
        var group = new ColumnBlock();
        group.Items.Add(Text(Words(150)));
        group.Items.Add(Html("<p>" + Words(100) + "</p>"));

        Assert.Equal(2, Minutes(group));
    }

    [Fact]
    public void BlocksOtherThanTextAndHtmlAreNotCounted()
    {
        var quote = new QuoteBlock { Body = Words(500) };

        Assert.Equal(1, Minutes(quote));
    }

    [Fact]
    public void BlockContentOverloadCountsItsBlocks()
    {
        var post = new DynamicPost();
        post.Blocks.Add(Text(Words(401)));

        Assert.Equal(3, ReadingTime.Calculate(post));
    }

    [Fact]
    public void NullBlockContentTakesOneMinute()
    {
        Assert.Equal(1, ReadingTime.Calculate((IBlockContent)null));
    }
}
