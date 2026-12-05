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

        /// <summary>Observation key holding the response media type, e.g. application/rss+xml (absent when the response names none).</summary>
        public const string ContentTypeKey = "contentType";

        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        /// <summary>Action seeding an archive page in the in-process host (parameters: title, optional slug; observes archiveId, archiveSlug, archivePermalink).</summary>
        public const string CreateArchiveAction = "CreateArchive";

        /// <summary>Action seeding a post in the in-process host (parameters: archiveId, title; optional published (null = draft, WebApiTestHost.FarFuture = future-dated), blockText, excerpt, category, slug, tags; observes postId).</summary>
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
            _baseUrl = host.BaseAddress;
            _host = host;
            _client = host.Client;
        }

        /// <summary>
        /// Creates a driver over an in-process Web API host (Piranha, its Web API and SQLite, no running site).
        /// </summary>
        /// <param name="allowAnonymousAccess">Whether the Web API serves callers without the API permission.</param>
        /// <param name="callerHasPermission">Whether the calling user holds the post API permission.</param>
        /// <param name="siteRouting">Whether Piranha's RoutingMiddleware serves archive pages too (off by default).</param>
        /// <param name="baseAddress">The scheme and host requests are made to, e.g. https://example.org.</param>
        /// <param name="routingOptions">Configures the RoutingMiddleware options (e.g. UseFeedRouting); null keeps the defaults.</param>
        /// <param name="echoRoutedRequest">Whether a request routing did not answer is answered with the routed path and query as plain text.</param>
        /// <returns>The driver; dispose it to stop the host.</returns>
        public static HttpDriver InProcess(
            bool allowAnonymousAccess = true,
            bool callerHasPermission = false,
            bool siteRouting = false,
            string baseAddress = WebApiTestHost.DefaultBaseAddress,
            Action<Piranha.AspNetCore.RoutingOptions> routingOptions = null,
            bool echoRoutedRequest = false) =>
            new HttpDriver(WebApiTestHost.Start(allowAnonymousAccess, callerHasPermission, siteRouting, baseAddress, routingOptions, echoRoutedRequest));

        /// <summary>Stops the in-process host, if this driver owns one.</summary>
        public void Dispose() => _host?.Dispose();

        /// <summary>Gets a page of the site.</summary>
        /// <param name="target">The site-relative path, e.g. /blog.</param>
        /// <returns>The observation: status, body and, when the response names one, the media type.</returns>
        public Result Fetch(string target)
        {
            try
            {
                var response = _client.GetAsync(_baseUrl + target).GetAwaiter().GetResult();
                var body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                var observation = new Dictionary<string, object> { [StatusKey] = (int)response.StatusCode, [BodyKey] = body };
                var mediaType = response.Content.Headers.ContentType?.MediaType;
                if (mediaType != null)
                {
                    observation[ContentTypeKey] = mediaType;
                }
                return new Result(response.IsSuccessStatusCode, observation);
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
                var id = _host.CreateArchive(
                    (string)parameters["title"],
                    Optional<string>(parameters, "slug"),
                    !parameters.TryGetValue("published", out var pub) || (bool)pub,
                    Optional<string>(parameters, "permission"));
                return new Result(true, new Dictionary<string, object>
                {
                    ["archiveId"] = id,
                    ["archiveSlug"] = _host.GetArchiveSlug(id),
                    ["archivePermalink"] = _host.GetArchivePermalink(id)
                });
            }
            if (_host != null && action == CreatePostAction)
            {
                var id = _host.CreatePost(
                    (Guid)parameters["archiveId"],
                    (string)parameters["title"],
                    Optional<DateTime?>(parameters, "published"),
                    Optional<string>(parameters, "blockText"),
                    Optional<string>(parameters, "excerpt"),
                    Optional<string>(parameters, "category"),
                    Optional<string>(parameters, "slug"),
                    Optional<IEnumerable<string>>(parameters, "tags"));
                return new Result(true, new Dictionary<string, object> { ["postId"] = id });
            }
            return new Result(false, new Dictionary<string, object> { ["error"] = "HttpDriver has no action " + action });
        }

        private static T Optional<T>(IReadOnlyDictionary<string, object> parameters, string key) =>
            parameters.TryGetValue(key, out var value) && value != null ? (T)value : default;
    }
}
