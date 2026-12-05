// AC-001 (a00e91a9-570c-4937-b010-0e2217fdc5ed)
// AC-002 (93bcaf09-5018-42fe-ab93-c7fd3512e993)
// AC-003 (17640bf9-74ca-49fa-8f64-f492fcc309cd)
// AC-004 (81a69323-7153-4b8d-ac3d-17d6588f3040)
// AC-005 (b615b468-ca1a-4e12-9f59-ddcc191373c7)
// AC-006 (d3bbeccb-be64-47f4-90b3-ca559218288d)
// AC-007 (08d71479-7d07-45c6-baa3-ae14296c94e5)
using System.Linq;
using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// The RSS feed of a blog archive (AC-001 to AC-007). AC-001 to AC-005 and AC-007 run in-process;
    /// AC-006 needs the SUT started with razorweb.start.sh and seeded once through GET /seed.
    /// </summary>
    public class ArchiveFeedTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-001
        // aura-scenario: Scenario: The archive's /rss address returns an RSS 2.0 document
        [Fact]
        public void FeedRequest_ArchiveWithPublishedPosts_ReturnsRssDocumentDescribingTheArchive()
        {
            var archiveWithPublishedPosts = new ArchiveSpec(published: 3);

            var feed = _dsl.ArchiveFeed(archiveWithPublishedPosts);

            Assert.Equal(200, feed.Status);
            Assert.Equal("application/rss+xml", feed.ContentType);
            Assert.True(feed.IsRss2, "The response is not an RSS 2.0 document");
            Assert.Equal(feed.Archive.Title, feed.ChannelTitle);
            Assert.Equal(feed.ArchiveUrl, feed.ChannelLink);
        }

        // AC-002
        // aura-scenario: Scenario: The feed lists the 20 newest published posts, newest first
        [Fact]
        public void FeedRequest_ArchiveWithTwentyFivePublishedPosts_ListsTheTwentyNewestNewestFirst()
        {
            var archiveWithTwentyFivePublishedPosts = new ArchiveSpec(published: 25);

            var feed = _dsl.ArchiveFeedItems(archiveWithTwentyFivePublishedPosts);

            Assert.Equal(200, feed.Status);
            Assert.Equal(feed.PublishedNewestFirst.Take(20), feed.Items.Select(i => i.Title));
        }

        // AC-002
        // aura-scenario: Scenario: The feed lists the 20 newest published posts, newest first
        [Fact]
        public void FeedRequest_ArchiveWithFivePublishedPosts_ListsAllFive()
        {
            var archiveWithFivePublishedPosts = new ArchiveSpec(published: 5);

            var feed = _dsl.ArchiveFeedItems(archiveWithFivePublishedPosts);

            Assert.Equal(200, feed.Status);
            Assert.Equal(feed.PublishedNewestFirst, feed.Items.Select(i => i.Title));
        }

        // AC-003
        // aura-scenario: Scenario: Each feed item shows title, permalink, excerpt, publish date and category
        [Fact]
        public void FeedItem_PublishedPostWithExcerptAndCategory_ShowsTitlePermalinkExcerptDateAndCategory()
        {
            var archiveWithOnePost = new ArchiveSpec(published: 1, excerpt: "A short excerpt of the post", category: "Travel");

            var feed = _dsl.ArchiveFeedItems(archiveWithOnePost);

            Assert.Equal(200, feed.Status);
            var item = Assert.Single(feed.Items);
            var seeded = feed.Archive.Published.Single();
            Assert.Equal(seeded.Title, item.Title);
            Assert.Equal(feed.PostUrl(seeded.Title), item.Link);
            Assert.Equal("A short excerpt of the post", item.Description);
            Assert.Equal(seeded.Date.Date, item.Published?.DateTime.Date);
            Assert.Equal("Travel", item.Category);
        }

        // AC-004
        // aura-scenario: Scenario: Drafts and future-dated posts are left out and take no place
        [Fact]
        public void FeedRequest_ArchiveWithDraftsAndFutureDatedPost_ListsExactlyTheTwentyNewestPublishedPosts()
        {
            var archiveWithUnpublishedPosts = new ArchiveSpec(published: 22, drafts: 2, futureDated: 1);

            var feed = _dsl.ArchiveFeedItems(archiveWithUnpublishedPosts);

            Assert.Equal(200, feed.Status);
            Assert.Equal(feed.PublishedNewestFirst.Take(20), feed.Items.Select(i => i.Title));
        }

        // AC-005
        // aura-scenario: Scenario: Every link in the feed is absolute
        [Fact]
        public void FeedRequest_SiteServedAtExampleOrg_EveryLinkStartsWithTheSiteAddress()
        {
            var archiveWithPublishedPosts = new ArchiveSpec(published: 3);

            var feed = _dsl.ArchiveFeed(archiveWithPublishedPosts, "https://example.org");

            Assert.Equal(200, feed.Status);
            Assert.NotEmpty(feed.Items);
            Assert.NotEmpty(feed.AllLinks);
            Assert.All(feed.AllLinks, link => Assert.StartsWith("https://example.org/", link));
        }

        // AC-001
        // aura-scenario: Scenario: With feed routing switched off the /rss address is not served as a feed
        [Fact]
        public void FeedRequest_FeedRoutingSwitchedOff_IsNotServedAsAFeed()
        {
            var answer = _dsl.ArchiveRssWithFeedRoutingOff();

            Assert.False(answer.IsFeed, "The /rss address was served as a feed although feed routing is off");
            Assert.True(answer.RoutedAsArchive, "The request did not fall through to the archive route: " + answer.Body);
        }

        // AC-001
        // aura-scenario: Scenario: A post whose slug is rss is served as the post, not as the feed
        [Fact]
        public void FeedRequest_ArchiveHoldsPostNamedRss_RoutesToThePostNotTheFeed()
        {
            var answer = _dsl.ArchiveRssAddressOfPostNamedRss();

            Assert.False(answer.IsFeed, "The /rss address was served as a feed although a post is named rss");
            Assert.True(answer.RoutedAsPost, "The request was not routed to the post named rss: " + answer.Body);
        }

        // AC-001
        // aura-scenario: Scenario: An unpublished archive's feed is not served, not even as a draft preview
        [Fact]
        public void FeedRequest_UnpublishedArchiveAsDraft_IsNotServed()
        {
            var feed = _dsl.UnpublishedArchiveFeedAsDraft();

            Assert.NotEqual(200, feed.Status);
            Assert.DoesNotContain(feed.Archive.Title, feed.Body);
            Assert.False(feed.IsRss2, "The unpublished archive was served as a feed");
        }

        // AC-001
        // aura-scenario: Scenario: A feed of an archive that requires a permission is not served to an anonymous caller
        [Fact]
        public void FeedRequest_ArchiveRequiringPermissionRequestedAnonymously_IsNotServed()
        {
            var feed = _dsl.PermissionRestrictedArchiveFeed();

            Assert.NotEqual(200, feed.Status);
            Assert.DoesNotContain(feed.Archive.Title, feed.Body);
            Assert.False(feed.IsRss2, "The restricted archive was served as a feed");
        }

        // AC-006
        // aura-scenario: Scenario: The RazorWeb archive page advertises the feed
        [Fact]
        public void ArchivePage_RazorWebBlog_AdvertisesTheRssFeedInItsHead()
        {
            var advertisedFeed = _dsl.ArchiveAdvertisesFeed();

            Assert.NotNull(advertisedFeed);
            Assert.EndsWith("/rss", advertisedFeed);
        }

        // AC-007
        // aura-scenario: Scenario: An archive with only drafts yields a valid empty feed
        [Fact]
        public void FeedRequest_ArchiveWithOnlyDrafts_ReturnsValidRssDocumentWithoutItems()
        {
            var archiveWithOnlyDrafts = new ArchiveSpec(published: 0, drafts: 3);

            var feed = _dsl.ArchiveFeed(archiveWithOnlyDrafts);

            Assert.Equal(200, feed.Status);
            Assert.True(feed.IsRss2, "The response is not an RSS 2.0 document");
            Assert.Empty(feed.Items);
        }
    }
}
