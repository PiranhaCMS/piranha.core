using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Reading time on the post page and the archive of the running RazorWeb site (AC-004, AC-005).
    /// Needs the SUT started with razorweb.start.sh and seeded once through GET /seed.
    /// </summary>
    public class ReadingTimePagesTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-004
        // aura-scenario: Scenario: Given a published post of about 600 words When a reader opens the post page Then the header shows 3 min read beside the published date
        // aura-scenario: 32911104-92f6-4e61-9952-3357469de5a3
        [Fact]
        public void PostPageShowsReadingTimeBesidePublishedDate()
        {
            var (shown, expected) = _dsl.PostPageShowsReadingTime();
            Assert.True(shown >= 1, "The post header shows no reading time");
            Assert.Equal(expected, shown);
        }

        // AC-005
        // aura-scenario: Scenario: Given an archive with several posts of different lengths When a reader opens the archive Then each post shows its own N min read
        // aura-scenario: 991f531e-f826-4b8f-8471-cd244d3a0270
        [Fact]
        public void ArchiveShowsReadingTimeForEachPost()
        {
            var cards = _dsl.ArchiveShowsReadingTimePerPost();
            Assert.NotEmpty(cards);
            foreach (var (shown, expected) in cards)
            {
                Assert.True(shown >= 1, "An archive card shows no reading time");
                Assert.Equal(expected, shown);
            }
        }
    }
}
