/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Piranha.AttributeBuilder;
using Piranha.Extend.Blocks;
using Piranha.Models;
using Piranha.Services;
using Xunit;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class PostReadingTimeTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private readonly Guid LONG_POST_ID = Guid.NewGuid();
    private readonly Guid EMPTY_POST_ID = Guid.NewGuid();

    [PageType(Title = "Reading time blog")]
    public class ReadingTimeBlog : Models.Page<ReadingTimeBlog> { }

    [PostType(Title = "Reading time post")]
    public class ReadingTimePost : Models.Post<ReadingTimePost> { }

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(ReadingTimeBlog))
                .AddType(typeof(ReadingTimePost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Reading Time Site",
                InternalId = "ReadingTimeSite",
                IsDefault = true
            });

            var blog = await ReadingTimeBlog.CreateAsync(api);
            blog.Id = BLOG_ID;
            blog.SiteId = SITE_ID;
            blog.Title = "Blog";
            await api.Pages.SaveAsync(blog);

            var longPost = await ReadingTimePost.CreateAsync(api);
            longPost.Id = LONG_POST_ID;
            longPost.BlogId = BLOG_ID;
            longPost.Title = "A long post";
            longPost.Category = new Taxonomy { Title = "Reading" };
            longPost.Blocks.Add(new TextBlock { Body = string.Join(" ", Enumerable.Repeat("word", 401)) });
            await api.Posts.SaveAsync(longPost);

            var emptyPost = await ReadingTimePost.CreateAsync(api);
            emptyPost.Id = EMPTY_POST_ID;
            emptyPost.BlogId = BLOG_ID;
            emptyPost.Title = "An empty post";
            emptyPost.Category = new Taxonomy { Title = "Reading" };
            await api.Posts.SaveAsync(emptyPost);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            foreach (var post in await api.Posts.GetAllAsync(BLOG_ID))
            {
                await api.Posts.DeleteAsync(post);
            }

            foreach (var type in await api.PostTypes.GetAllAsync())
            {
                await api.PostTypes.DeleteAsync(type);
            }

            await api.Pages.DeleteAsync(BLOG_ID);

            foreach (var type in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(type);
            }

            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    [Fact]
    public async Task SavedPostWithBlocksHasTheReadingTimeOfItsBlocks()
    {
        using (var api = CreateApi())
        {
            var minutes = await api.Posts.GetReadingTimeAsync(LONG_POST_ID);

            Assert.Equal(3, minutes);
        }
    }

    [Fact]
    public async Task ListSummaryHasNoBlocksButTheExtensionStillFindsTheReadingTime()
    {
        using (var api = CreateApi())
        {
            var info = await api.Posts.GetByIdAsync<PostInfo>(LONG_POST_ID);

            Assert.Equal(1, ReadingTime.Calculate(info));
            Assert.Equal(3, await api.Posts.GetReadingTimeAsync(info.Id));
        }
    }

    [Fact]
    public async Task SavedPostWithoutBlocksTakesOneMinute()
    {
        using (var api = CreateApi())
        {
            Assert.Equal(1, await api.Posts.GetReadingTimeAsync(EMPTY_POST_ID));
        }
    }

    [Fact]
    public async Task UnknownPostIdTakesOneMinute()
    {
        using (var api = CreateApi())
        {
            Assert.Equal(1, await api.Posts.GetReadingTimeAsync(Guid.NewGuid()));
        }
    }

    [Fact]
    public async Task NullServiceFailsFast()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => PostServiceExtensions.GetReadingTimeAsync(null, Guid.NewGuid()));
    }
}
