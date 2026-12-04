using System;
using System.Collections.Generic;
using System.Net.Http;

namespace Piranha.Acceptance.Drivers
{
    /// <summary>
    /// Layer 3: the HTTP driver. The only place that talks to the running
    /// RazorWeb site, or to an in-process Web API host; the DSL sees only the
    /// observed status and body.
    /// </summary>
    public sealed class HttpDriver : IAcceptanceDriver, IDisposable
    {
        /// <summary>Observation key holding the HTTP status code.</summary>
        public const string StatusKey = "status";

        /// <summary>Observation key holding the response body.</summary>
        public const string BodyKey = "body";

        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        /// <summary>Action seeding an archive page in the in-process host (parameters: title; observes archiveId).</summary>
        public const string CreateArchiveAction = "CreateArchive";

        /// <summary>Action seeding a post in the in-process host (parameters: archiveId, title, published, blockText; observes postId).</summary>
        public const string CreatePostAction = "CreatePost";

        private readonly string _baseUrl;
        private readonly HttpClient _client;
        private readonly WebApiTestHost _host;

        /// <summary>Creates a driver over the SUT base URL (AURA_ACCEPTANCE_BASE_URL, default http://localhost:5080).</summary>
        public HttpDriver()
        {
            _baseUrl = (Environment.GetEnvironmentVariable("AURA_ACCEPTANCE_BASE_URL") ?? "http://localhost:5080").TrimEnd('/');
            _client = Client;
        }

        private HttpDriver(WebApiTestHost host)
        {
            _baseUrl = string.Empty;
            _host = host;
            _client = host.Client;
        }

        /// <summary>
        /// Creates a driver over an in-process Web API host (Piranha, its Web API and SQLite, no running site).
        /// </summary>
        /// <param name="allowAnonymousAccess">Whether the Web API serves callers without the API permission.</param>
        /// <param name="callerHasPermission">Whether the calling user holds the post API permission.</param>
        /// <returns>The driver; dispose it to stop the host.</returns>
        public static HttpDriver InProcess(bool allowAnonymousAccess = true, bool callerHasPermission = false) =>
            new HttpDriver(WebApiTestHost.Start(allowAnonymousAccess, callerHasPermission));

        /// <summary>Stops the in-process host, if this driver owns one.</summary>
        public void Dispose() => _host?.Dispose();

        /// <summary>Gets a page of the site.</summary>
        /// <param name="target">The site-relative path, e.g. /blog.</param>
        /// <returns>The observation: status and body.</returns>
        public Result Fetch(string target)
        {
            try
            {
                var response = _client.GetAsync(_baseUrl + target).GetAwaiter().GetResult();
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

        /// <summary>Runs a named seeding operation against the in-process host; the running site has none.</summary>
        /// <param name="action">The operation: CreateArchive or CreatePost.</param>
        /// <param name="parameters">The arguments.</param>
        /// <returns>The observation, or a failed result for an unknown operation.</returns>
        public Result Exec(string action, IReadOnlyDictionary<string, object> parameters)
        {
            if (_host != null && action == CreateArchiveAction)
            {
                var id = _host.CreateArchive((string)parameters["title"]);
                return new Result(true, new Dictionary<string, object> { ["archiveId"] = id });
            }
            if (_host != null && action == CreatePostAction)
            {
                var id = _host.CreatePost(
                    (Guid)parameters["archiveId"],
                    (string)parameters["title"],
                    (DateTime?)parameters["published"],
                    (string)parameters["blockText"]);
                return new Result(true, new Dictionary<string, object> { ["postId"] = id });
            }
            return new Result(false, new Dictionary<string, object> { ["error"] = "HttpDriver has no action " + action });
        }
    }
}
