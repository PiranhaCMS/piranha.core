using System.Collections.Generic;

namespace Piranha.Acceptance.Drivers
{
    /// <summary>
    /// Layer 3 contract: the channel-agnostic driver. Only classes in this
    /// folder may touch the SUT (HTTP, reflection, processes).
    /// </summary>
    public interface IAcceptanceDriver
    {
        /// <summary>Passive retrieval or navigation of a target.</summary>
        /// <param name="target">What to fetch: a type name, a path or a URL.</param>
        /// <returns>The observation.</returns>
        Result Fetch(string target);

        /// <summary>Active, named domain operation.</summary>
        /// <param name="action">The operation to run.</param>
        /// <param name="parameters">The operation's named arguments.</param>
        /// <returns>The observation.</returns>
        Result Exec(string action, IReadOnlyDictionary<string, object> parameters);
    }

    /// <summary>
    /// What a driver observed: success plus a flat set of named values.
    /// </summary>
    public sealed class Result
    {
        /// <summary>Creates a result.</summary>
        /// <param name="ok">Whether the operation succeeded.</param>
        /// <param name="observation">The observed values.</param>
        public Result(bool ok, IDictionary<string, object> observation)
        {
            Ok = ok;
            Observation = observation;
        }

        /// <summary>Gets whether the operation succeeded.</summary>
        public bool Ok { get; }

        /// <summary>Gets the observed values.</summary>
        public IDictionary<string, object> Observation { get; }
    }
}
