// AC-001 (2985f83d-3d98-42e9-a0ba-586464ead6bf)
// AC-002 (d5f3d5ef-2822-46fc-8c2c-5e0a00732c62)
// AC-003 (f4758de3-b85d-4406-bc3a-99bb71c08c34)
// AC-004 (ff7b1c6d-87e1-4b16-b1f1-0af00535eba4)
using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Unknown URLs under a blog archive answer 404 (AC-001 to AC-004), all in-process through the
    /// site-routing host: a request routing leaves unrouted is answered 404, a routed one echoes its route.
    /// </summary>
    public class ArchiveUnknownSegmentTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static ArchiveSpec ArchiveWithPostHelloCategoryTravelAndTagHoliday() =>
            new ArchiveSpec(published: 2, category: "Travel", tag: "Holiday", postSlug: "hello");

        // AC-001
        // aura-scenario: Scenario: An unknown segment after the archive answers 404
        [Theory]
        [InlineData("no-such-post")]
        [InlineData("2024/no-such-thing")]
        [InlineData("page/abc")]
        [InlineData("category")]
        public void ArchiveRequest_UnknownSegment_Answers404(string relativePath)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath);

            Assert.True(answer.Status == 404, "Expected 404 for /" + relativePath + " but got " + answer.Status + ": " + answer.Body);
        }

        // AC-002
        // aura-scenario: Scenario: An unknown category or tag slug answers 404
        [Fact]
        public void ArchiveRequest_UnknownCategorySlug_Answers404()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "category/no-such-category");

            Assert.True(answer.Status == 404, "Expected 404 but got " + answer.Status + ": " + answer.Body);
        }

        // AC-002
        // aura-scenario: Scenario: An unknown category or tag slug answers 404
        [Fact]
        public void ArchiveRequest_UnknownTagSlug_Answers404()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "tag/no-such-tag");

            Assert.True(answer.Status == 404, "Expected 404 but got " + answer.Status + ": " + answer.Body);
        }

        // AC-003
        // aura-scenario: Scenario: Every valid archive form still filters the archive as before
        [Theory]
        [InlineData("2024", "year")]
        [InlineData("2024/3", "year,month")]
        [InlineData("category/travel", "category")]
        [InlineData("tag/holiday", "tag")]
        [InlineData("page/2", "page,pagenum")]
        [InlineData("2024/3/category/travel/page/2", "year,month,category,page,pagenum")]
        [InlineData("category/travel/page/2", "category,page,pagenum")]
        public void ArchiveRequest_ValidForm_FiltersTheArchiveByEveryGivenParameter(string relativePath, string expectedParameters)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath);

            Assert.Equal(200, answer.Status);
            Assert.True(answer.RoutedAsArchive, "/" + relativePath + " was not routed as the archive: " + answer.Body);
            foreach (var parameter in expectedParameters.Split(','))
            {
                Assert.True(answer.Query.ContainsKey(parameter), "/" + relativePath + " lost the " + parameter + " filter: " + answer.Body);
            }
            Assert.Equal(expectedParameters.Split(',').Length + 1 + (answer.Query.ContainsKey("startpage") ? 1 : 0), answer.Query.Count);
        }

        // AC-004
        // aura-scenario: Scenario: The archive, a post and the feed are unaffected
        [Fact]
        public void ArchiveRequest_ArchiveUrlItself_ReturnsTheArchive()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), string.Empty);

            Assert.Equal(200, answer.Status);
            Assert.True(answer.RoutedAsArchive, "The archive url was not routed as the archive: " + answer.Body);
        }

        // AC-004
        // aura-scenario: Scenario: The archive, a post and the feed are unaffected
        [Fact]
        public void ArchiveRequest_PostSlug_ReturnsThePost()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "hello");

            Assert.Equal(200, answer.Status);
            Assert.StartsWith("/post?id=", answer.Body);
        }

        // AC-004
        // aura-scenario: Scenario: The archive, a post and the feed are unaffected
        [Fact]
        public void ArchiveRequest_Rss_ReturnsTheFeed()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "rss");

            Assert.Equal(200, answer.Status);
            Assert.True(answer.IsFeed, "The /rss address was not served as a feed: " + answer.Body);
        }
    }
}
