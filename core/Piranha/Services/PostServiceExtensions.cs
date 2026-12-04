/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Piranha.Models;

namespace Piranha.Services;

/// <summary>
/// Extension methods for <see cref="IPostService"/>.
/// </summary>
public static class PostServiceExtensions
{
    /// <summary>
    /// Gets the reading time of the post with the given id.
    /// </summary>
    /// <remarks>
    /// List summaries such as <see cref="PostInfo"/> carry no blocks, so their reading time
    /// cannot be calculated from the summary itself. This loads the full post once through
    /// the service, so the result follows the service's per-post cache.
    /// </remarks>
    /// <param name="service">The post service.</param>
    /// <param name="postId">The post id.</param>
    /// <returns>The reading time in whole minutes, at least 1. A missing post counts as no content.</returns>
    public static async Task<int> GetReadingTimeAsync(this IPostService service, Guid postId)
    {
        ArgumentNullException.ThrowIfNull(service);

        var post = await service.GetByIdAsync<DynamicPost>(postId).ConfigureAwait(false);

        return ReadingTime.Calculate(post);
    }
}
