/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.Net;
using System.Text.RegularExpressions;
using Piranha.Extend;
using Piranha.Extend.Blocks;

namespace Piranha.Models;

/// <summary>
/// Estimates how long a piece of content takes to read.
/// </summary>
/// <remarks>
/// Only the body of <see cref="TextBlock"/> and <see cref="HtmlBlock"/> counts, also when
/// nested in a <see cref="BlockGroup"/>. List summaries such as <see cref="PostInfo"/> carry
/// no blocks, so calling <see cref="Calculate(IBlockContent)"/> on one always returns 1;
/// use the post service extension to get the reading time of a stored post. HTML is
/// stripped with a regular expression, not parsed: the text of script and style elements
/// and of comments is counted as words.
/// </remarks>
public static class ReadingTime
{
    /// <summary>
    /// The reading speed, in words per minute.
    /// </summary>
    public const int WordsPerMinute = 200;

    private static readonly Regex Tags = new Regex("<[^>]*>", RegexOptions.Compiled);

    private static readonly Regex Whitespace = new Regex(@"\s+", RegexOptions.Compiled);

    /// <summary>
    /// Calculates the reading time of the blocks of the given content.
    /// </summary>
    /// <param name="content">The content, can be null.</param>
    /// <returns>The reading time in whole minutes, at least 1.</returns>
    public static int Calculate(IBlockContent content)
    {
        return Calculate(content?.Blocks);
    }

    /// <summary>
    /// Calculates the reading time of the given blocks.
    /// </summary>
    /// <param name="blocks">The blocks, can be null.</param>
    /// <returns>The reading time in whole minutes, at least 1.</returns>
    public static int Calculate(IEnumerable<Block> blocks)
    {
        var words = CountWords(blocks);

        return Math.Max(1, (int)Math.Ceiling(words / (double)WordsPerMinute));
    }

    private static int CountWords(IEnumerable<Block> blocks)
    {
        var words = 0;

        if (blocks == null)
        {
            return words;
        }

        foreach (var block in blocks)
        {
            switch (block)
            {
                case TextBlock text:
                    words += CountWords(text.Body?.Value, false);
                    break;
                case HtmlBlock html:
                    words += CountWords(html.Body?.Value, true);
                    break;
                case BlockGroup group:
                    words += CountWords(group.Items);
                    break;
            }
        }
        return words;
    }

    private static int CountWords(string value, bool isHtml)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0;
        }

        if (isHtml)
        {
            value = WebUtility.HtmlDecode(Tags.Replace(value, " "));
        }
        value = value.Replace(' ', ' ').Trim();

        return value.Length == 0 ? 0 : Whitespace.Split(value).Length;
    }
}
