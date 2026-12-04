using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Reading time of a post, through the core library (AC-001 to AC-003).
    /// </summary>
    public class ReadingTimeTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-001
        // aura-scenario: Scenario: Given a post with 401 words When its reading time is calculated Then it is 3 minutes
        // aura-scenario: b7aa6e13-e502-4ad5-86d8-7bb20892e065
        [Fact]
        public void PostWith401WordsTakesThreeMinutes()
        {
            Assert.Equal(3, _dsl.ReadingTimeOfPostWithWords(401));
        }

        // AC-001
        // aura-scenario: 4e113179-9802-4f37-b533-b819570a496f
        [Fact]
        public void PostWithExactly200WordsTakesOneMinute()
        {
            Assert.Equal(1, _dsl.ReadingTimeOfPostWithWords(200));
        }

        // AC-002
        // aura-scenario: Scenario: Given a post with no blocks When its reading time is calculated Then it is 1 minute
        // aura-scenario: 1ba6a321-8440-4e3c-8f59-6729dc29b160
        [Fact]
        public void PostWithNoBlocksTakesOneMinute()
        {
            Assert.Equal(1, _dsl.ReadingTimeOfPostWithNoBlocks());
        }

        // AC-003
        // aura-scenario: Scenario: Given an HTML block of 200 words wrapped in tags and attributes When its reading time is calculated Then it is 1 minute, the same as the same words as plain text
        // aura-scenario: db8c737f-6e56-49e6-95ee-36280c213c0b
        [Fact]
        public void HtmlBlockOf200WordsTakesOneMinuteLikePlainText()
        {
            Assert.Equal(1, _dsl.ReadingTimeOfHtmlBlockWithWords(200));
            Assert.Equal(_dsl.ReadingTimeOfPostWithWords(200), _dsl.ReadingTimeOfHtmlBlockWithWords(200));
        }
    }
}
