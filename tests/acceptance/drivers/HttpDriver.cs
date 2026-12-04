using System;
using System.Collections.Generic;
using System.Net.Http;

namespace Piranha.Acceptance.Drivers
{
    /// <summary>
    /// Layer 3: the HTTP driver. The only place that talks to the running
    /// RazorWeb site; the DSL sees only the observed status and body.
    /// </summary>
    public sealed class HttpDriver : IAcceptanceDriver
    {
        /// <summary>Observation key holding the HTTP status code.</summary>
        public const string StatusKey = "status";

        /// <summary>Observation key holding the response body.</summary>
        public const string BodyKey = "body";

        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        private readonly string _baseUrl;

        /// <summary>Creates a driver over the SUT base URL (AURA_ACCEPTANCE_BASE_URL, default http://localhost:5080).</summary>
        public HttpDriver()
        {
            _baseUrl = (Environment.GetEnvironmentVariable("AURA_ACCEPTANCE_BASE_URL") ?? "http://localhost:5080").TrimEnd('/');
        }

        /// <summary>Gets a page of the site.</summary>
        /// <param name="target">The site-relative path, e.g. /blog.</param>
        /// <returns>The observation: status and body.</returns>
        public Result Fetch(string target)
        {
            try
            {
                var response = Client.GetAsync(_baseUrl + target).GetAwaiter().GetResult();
                var body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return new Result(
                    response.IsSuccessStatusCode,
                    new Dictionary<string, object> { [StatusKey] = (int)response.StatusCode, [BodyKey] = body });
            }
            catch (HttpRequestException ex)
            {
                return new Result(false, new Dictionary<string, object> { ["error"] = ex.Message });
            }
        }

        /// <summary>Not used by this driver: the site has no named domain operations.</summary>
        /// <param name="action">The operation.</param>
        /// <param name="parameters">The arguments.</param>
        /// <returns>A failed result.</returns>
        public Result Exec(string action, IReadOnlyDictionary<string, object> parameters) =>
            new Result(false, new Dictionary<string, object> { ["error"] = "HttpDriver has no action " + action });
    }
}
