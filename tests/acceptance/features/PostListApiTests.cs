using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Listing the posts of an archive through the Web API (AC-001 to AC-006).
    /// </summary>
    public class PostListApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-001
        // aura-scenario: Scenario: Posts of an archive are returned page by page, newest first, with defaults 0 and 10
        // aura-scenario: e7a99643-9ad8-4a61-a4d8-a88b9b6ac621
        [Fact]
        public void SecondPageOfTen_ArchiveWithTwentyFivePublishedPosts_ReturnsEleventhToTwentiethNewest()
        {
            var archiveWithTwentyFivePublishedPosts = new ArchiveSpec(published: 25);

            var outcome = _dsl.PostListPage(archiveWithTwentyFivePublishedPosts, index: 1, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(outcome.PublishedNewestFirst.Skip(10).Take(10), outcome.Posts.Select(p => p.Title));
        }

        // AC-001
        // aura-scenario: ca77f9ac-fd8a-43bf-8af5-67f0e486ef7f
        [Fact]
        public void ListWithoutPaging_ArchiveWithFifteenPublishedPosts_ReturnsTenNewest()
        {
            var archiveWithFifteenPublishedPosts = new ArchiveSpec(published: 15);

            var outcome = _dsl.PostListPage(archiveWithFifteenPublishedPosts);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(outcome.PublishedNewestFirst.Take(10), outcome.Posts.Select(p => p.Title));
        }

        // AC-002
        // aura-scenario: Scenario: Drafts are never returned and take up no space in a page
        // aura-scenario: 7d0edef2-ec3f-4a79-954f-307a8e954367
        [Fact]
        public void FirstPageOfTen_ArchiveWithThreePublishedPostsAndTwoDrafts_ReturnsOnlyThePublishedPosts()
        {
            var archiveWithDrafts = new ArchiveSpec(published: 3, drafts: 2);

            var outcome = _dsl.PostListPage(archiveWithDrafts, index: 0, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(outcome.PublishedNewestFirst, outcome.Posts.Select(p => p.Title));
        }

        // AC-003
        // aura-scenario: Scenario: Each returned post is post info without content blocks
        // aura-scenario: b56b428c-04cb-498d-99ae-5d54dbfcafe5
        [Fact]
        public void ListEntry_PublishedPostWithContentBlocks_ShowsSummaryFieldsAndNoBlocks()
        {
            var (status, entry) = _dsl.PostListEntryFields();

            Assert.Equal(200, status);
            Assert.NotNull(entry);
            Assert.False(string.IsNullOrEmpty(entry.Title));
            Assert.False(string.IsNullOrEmpty(entry.Slug));
            Assert.NotNull(entry.Published);
            Assert.False(entry.HasBlocks);
        }

        // AC-004
        // aura-scenario: Scenario: An unknown archive id is answered with 404
        // aura-scenario: 8d6af1f6-7f7a-4acd-8ce4-1ce972cdcc6e
        [Fact]
        public void List_UnknownArchive_RespondsNotFound()
        {
            Assert.Equal(404, _dsl.PostListStatusForUnknownArchive());
        }

        // AC-005
        // aura-scenario: Scenario: An archive without published posts yields an empty list
        // aura-scenario: d719a8e7-09cc-435d-a9b7-911a5029491b
        [Fact]
        public void List_ArchiveWithOnlyDrafts_RespondsOkWithAnEmptyList()
        {
            var archiveWithOnlyDrafts = new ArchiveSpec(published: 0, drafts: 2);

            var outcome = _dsl.PostListPage(archiveWithOnlyDrafts);

            Assert.Equal(200, outcome.Status);
            Assert.Empty(outcome.Posts);
        }

        // AC-006
        // aura-scenario: Scenario: The list follows the same access rules as the other post endpoints
        // aura-scenario: fbd9a31e-3c9e-4b55-9e47-b5e1ddb3e8dc
        [Fact]
        public void List_AnonymousAccessDisabledAndCallerLacksPermission_RespondsUnauthorized()
        {
            var (status, _) = _dsl.PostListStatusForCaller(anonymousAllowed: false, callerHasPermission: false);

            Assert.Equal(401, status);
        }

        // AC-006
        // aura-scenario: 3db65434-a2ef-42ae-b7c4-249c42b99e15
        [Fact]
        public void List_AnonymousAccessEnabled_ReturnsTheList()
        {
            var (status, listed) = _dsl.PostListStatusForCaller(anonymousAllowed: true, callerHasPermission: false);

            Assert.Equal(200, status);
            Assert.Equal(2, listed);
        }

        // Brief assumption (invalid paging is a bad request): not tied to an acceptance criterion.
        [Theory]
        [InlineData(-1, 10)]
        [InlineData(0, 0)]
        public void List_InvalidPaging_RespondsBadRequest(int index, int pageSize)
        {
            var outcome = _dsl.PostListPage(new ArchiveSpec(published: 2), index, pageSize);

            Assert.Equal(400, outcome.Status);
        }
    }
}
