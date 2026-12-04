using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Bootstrap smoke: proves the four layers wire together.
    /// </summary>
    public class HelloWorldTests
    {
        // AC-000: bootstrap smoke
        // aura-scenario: Scenario: The Piranha core library exposes its public API
        [Fact]
        public void PublicApiIsExposed()
        {
            var dsl = new AcceptanceDsl(new LibraryDriver());
            Assert.True(dsl.ExposesPublicApi("Piranha.App"));
        }
    }
}
