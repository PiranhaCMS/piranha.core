// red-first stub — AC-001 (872862c1-66cf-48ba-ba5a-ef900be1db7d)
// red-first stub — AC-002 (db3cad6e-c8af-492f-8dae-50bf7a5aa24f)
// red-first stub — AC-003 (f7483369-c3bd-4175-83ce-12be2bfc082d)
// red-first stub — AC-004 (3d80b858-cc8d-4c46-8715-476e031008f6)
// red-first stub — AC-005 (827e8e0a-9beb-4b8c-b1f9-c741720cbbbc)
// red-first stub — AC-006 (f57d5efb-e4b9-4871-9d9a-7bce38054f6a)
// Scaffolded by `aura acceptance scaffold` (#1248).
// These acceptance-map rows have no real verification yet — each fails (RED) until one lands.
using Xunit;

namespace Piranha.Acceptance.Features
{
    public class PostListApiTests
    {
        // aura-scenario: Scenario: Posts of an archive are returned page by page, newest first, with defaults 0 and 10
        [Fact]
        public void AC001RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Drafts are never returned and take up no space in a page
        [Fact]
        public void AC002RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Each returned post is post info without content blocks
        [Fact]
        public void AC003RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: An unknown archive id is answered with 404
        [Fact]
        public void AC004RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: An archive without published posts yields an empty list
        [Fact]
        public void AC005RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: The list follows the same access rules as the other post endpoints
        [Fact]
        public void AC006RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }
    }
}
