using System;
using System.IO;
using System.Net.Http;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Piranha.AspNetCore;
using Piranha.AspNetCore.Services;
using Piranha.AttributeBuilder;
using Piranha.AspNetCore.Http;
using Piranha.Data.EF.SQLite;
using Piranha.Extend.Blocks;
using Piranha.Models;
using Piranha.Security;
using Piranha.WebApi;

namespace Piranha.Acceptance.Drivers
{
    /// <summary>
    /// An archive page type used to seed blog archives through the host.
    /// </summary>
    [PageType(Title = "Acceptance archive", IsArchive = true)]
    public class AcceptanceArchive : Page<AcceptanceArchive>
    {
    }

    /// <summary>
    /// A post type used to seed posts through the host.
    /// </summary>
    [PostType(Title = "Acceptance post")]
    public class AcceptancePost : Post<AcceptancePost>
    {
    }

    /// <summary>
    /// Layer 3 helper: an in-process ASP.NET Core test server that hosts Piranha
    /// and its Web API over SQLite, so the Web API endpoints can be driven without
    /// a running site. Piranha keeps its content types, its migrations and the
    /// Web API's anonymous-access switch in static state, so one database file is
    /// shared by every host of the process (tests seed archives with their own
    /// ids) and only one host is alive at a time: creating a host waits until the
    /// previous one is disposed.
    /// </summary>
    public sealed class WebApiTestHost : IDisposable
    {
        private static readonly SemaphoreSlim HostLock = new SemaphoreSlim(1, 1);
        private static readonly object InitLock = new object();
        private static readonly string DatabaseFile =
            Path.Combine(Path.GetTempPath(), "piranha-acceptance-" + Guid.NewGuid().ToString("N") + ".db");
        private static bool _initialized;

        private readonly TestServer _server;
        private readonly Caller _caller;

        /// <summary>The base address used when none is given.</summary>
        public const string DefaultBaseAddress = "http://localhost";

        /// <summary>A published date far in the past; add days to order posts. Never relative to the wall clock.</summary>
        public static readonly DateTime FarPast = new DateTime(2000, 1, 1, 12, 0, 0);

        /// <summary>A published date far in the future, so a post stays unpublished-yet.</summary>
        public static readonly DateTime FarFuture = new DateTime(2999, 1, 1, 12, 0, 0);

        private WebApiTestHost(TestServer server, Caller caller, string baseAddress)
        {
            _server = server;
            _caller = caller;
            BaseAddress = baseAddress;
            server.BaseAddress = new Uri(baseAddress + "/");
            Client = server.CreateClient();
        }

        /// <summary>Gets the address (scheme and host, no trailing slash) the host answers on.</summary>
        public string BaseAddress { get; }

        /// <summary>Gets the client that calls the host over the in-memory pipe.</summary>
        public HttpClient Client { get; }

        /// <summary>
        /// Starts a host.
        /// </summary>
        /// <param name="allowAnonymousAccess">Whether the Web API serves callers without the API permission.</param>
        /// <param name="callerHasPermission">Whether the calling user holds the post API permission.</param>
        /// <param name="siteRouting">Whether Piranha's RoutingMiddleware serves the site's pages (archives) as well; off by default.</param>
        /// <param name="baseAddress">The scheme and host requests are made to, e.g. https://example.org.</param>
        /// <param name="routingOptions">Configures the RoutingMiddleware options (e.g. UseFeedRouting); null keeps the defaults.</param>
        /// <param name="echoRoutedRequest">Whether a request the routing middleware did not answer is answered with the routed path and query as plain text (e.g. /post?id=..), so the route chosen is observable; needs <paramref name="siteRouting"/>.</param>
        /// <returns>The running host; dispose it to release it.</returns>
        public static WebApiTestHost Start(
            bool allowAnonymousAccess = true,
            bool callerHasPermission = false,
            bool siteRouting = false,
            string baseAddress = DefaultBaseAddress,
            Action<RoutingOptions> routingOptions = null,
            bool echoRoutedRequest = false)
        {
            HostLock.Wait();
            try
            {
                var caller = new Caller { HasPermission = callerHasPermission };
                var builder = new WebHostBuilder()
                    .ConfigureLogging(l => l.ClearProviders())
                    .ConfigureServices(services =>
                    {
                        services.AddSingleton(caller);
                        services.AddPiranhaEF<SQLiteDb>(db => db.UseSqlite("Filename=" + DatabaseFile));
                        services.AddPiranha();
                        services.AddMemoryCache();
                        services.AddAuthorization(o => o.AddPolicy(MembersPermission, p => p.RequireClaim(MembersPermission)));
                        services.AddPiranhaApi(o => o.AllowAnonymousAccess = allowAnonymousAccess);
                        services.AddAuthentication(CallerAuthHandler.Scheme)
                            .AddScheme<AuthenticationSchemeOptions, CallerAuthHandler>(CallerAuthHandler.Scheme, null);
                        services.AddControllers().AddApplicationPart(typeof(PostApiController).Assembly);
                        if (siteRouting)
                        {
                            services.AddScoped<IApplicationService, ApplicationService>();
                            if (routingOptions != null)
                            {
                                services.Configure(routingOptions);
                            }
                        }
                    })
                    .Configure(app =>
                    {
                        if (siteRouting)
                        {
                            const string OriginalPath = "acceptance.originalPath";
                            app.Use(async (context, next) =>
                            {
                                context.Items[OriginalPath] = context.Request.Path.Value;
                                await next();
                            });
                            app.UseMiddleware<RoutingMiddleware>();
                            if (echoRoutedRequest)
                            {
                                app.Run(async context =>
                                {
                                    // A request routing left untouched was not routed anywhere: like any host
                                    // with nothing left to serve it, answer 404 (and still show the path).
                                    var routed = !string.Equals((string)context.Items[OriginalPath], context.Request.Path.Value, StringComparison.Ordinal);
                                    context.Response.StatusCode = routed ? 200 : 404;
                                    context.Response.ContentType = "text/plain";
                                    await context.Response.WriteAsync(context.Request.Path + context.Request.QueryString.ToString());
                                });
                            }
                        }
                        app.UseRouting();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(e => e.MapControllers());
                    });
                var server = new TestServer(builder);
                EnsureInitialized(server);
                return new WebApiTestHost(server, caller, (baseAddress ?? DefaultBaseAddress).TrimEnd('/'));
            }
            catch
            {
                HostLock.Release();
                throw;
            }
        }

        /// <summary>
        /// Creates an archive page.
        /// </summary>
        /// <param name="title">The archive title.</param>
        /// <param name="slug">The archive slug; null lets Piranha derive it from the title. The database is shared by every host of the process, so use a unique slug.</param>
        /// <param name="published">Whether the archive is published; false leaves it a draft.</param>
        /// <param name="permission">A public permission the archive requires, or null for none.</param>
        /// <returns>The archive id.</returns>
        public Guid CreateArchive(string title, string slug = null, bool published = true, string permission = null)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var site = api.Sites.GetDefaultAsync().GetAwaiter().GetResult();
                var page = AcceptanceArchive.CreateAsync(api).GetAwaiter().GetResult();
                page.Id = Guid.NewGuid();
                page.SiteId = site.Id;
                page.Title = title;
                page.Slug = slug;
                page.Published = published ? FarPast : (DateTime?)null;
                if (permission != null)
                {
                    page.Permissions.Add(permission);
                }
                api.Pages.SaveAsync(page).GetAwaiter().GetResult();
                return page.Id;
            }
        }

        /// <summary>
        /// Gets the saved slug of an archive.
        /// </summary>
        /// <param name="archiveId">The archive id.</param>
        /// <returns>The slug, e.g. blog.</returns>
        public string GetArchiveSlug(Guid archiveId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return api.Pages.GetByIdAsync<PageBase>(archiveId).GetAwaiter().GetResult().Slug;
            }
        }

        /// <summary>
        /// Gets the saved permalink (site-relative url) of an archive.
        /// </summary>
        /// <param name="archiveId">The archive id.</param>
        /// <returns>The permalink, e.g. /blog; append /rss for the feed.</returns>
        public string GetArchivePermalink(Guid archiveId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return api.Pages.GetByIdAsync<PageBase>(archiveId).GetAwaiter().GetResult().Permalink;
            }
        }

        /// <summary>
        /// Creates a post in an archive.
        /// </summary>
        /// <param name="archiveId">The archive id.</param>
        /// <param name="title">The post title.</param>
        /// <param name="published">The published date: null for a draft, <see cref="FarFuture"/> for a future-dated post, otherwise a past date.</param>
        /// <param name="blockText">The text of a content block, or null for a post without blocks.</param>
        /// <param name="excerpt">The excerpt, or null for none.</param>
        /// <param name="category">The category title; null uses "Acceptance".</param>
        /// <param name="slug">The post slug; null lets Piranha derive it from the title.</param>
        /// <param name="tags">The tag titles of the post, or null for none.</param>
        /// <returns>The post id.</returns>
        public Guid CreatePost(
            Guid archiveId,
            string title,
            DateTime? published,
            string blockText = null,
            string excerpt = null,
            string category = null,
            string slug = null,
            System.Collections.Generic.IEnumerable<string> tags = null)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var post = AcceptancePost.CreateAsync(api).GetAwaiter().GetResult();
                post.Id = Guid.NewGuid();
                post.BlogId = archiveId;
                post.Title = title;
                post.Slug = slug;
                post.Excerpt = excerpt;
                post.Category = new Taxonomy { Title = category ?? "Acceptance" };
                post.Published = published;
                if (tags != null)
                {
                    foreach (var tag in tags)
                    {
                        post.Tags.Add(new Taxonomy { Title = tag });
                    }
                }
                if (blockText != null)
                {
                    post.Blocks.Add(new TextBlock { Body = blockText });
                }
                api.Posts.SaveAsync(post).GetAwaiter().GetResult();
                return post.Id;
            }
        }

        /// <summary>Stops the host and lets the next one start.</summary>
        public void Dispose()
        {
            Client.Dispose();
            _server.Dispose();
            HostLock.Release();
        }

        private static void EnsureInitialized(TestServer server)
        {
            lock (InitLock)
            {
                if (_initialized)
                {
                    return;
                }
                using (var scope = server.Services.CreateScope())
                {
                    var api = scope.ServiceProvider.GetRequiredService<IApi>();
                    App.Init(api);
                    App.Permissions["Acceptance"].Add(new PermissionItem { Name = MembersPermission, Title = "Acceptance members" });
                    new ContentTypeBuilder(api)
                        .AddType(typeof(AcceptanceArchive))
                        .AddType(typeof(AcceptancePost))
                        .Build();
                    if (api.Sites.GetDefaultAsync().GetAwaiter().GetResult() == null)
                    {
                        api.Sites.SaveAsync(new Site
                        {
                            Id = Guid.NewGuid(),
                            Title = "Acceptance site",
                            InternalId = "AcceptanceSite",
                            IsDefault = true
                        }).GetAwaiter().GetResult();
                    }
                }
                _initialized = true;
            }
        }

        /// <summary>A public permission that no caller holds, for archives that are restricted.</summary>
        public const string MembersPermission = "AcceptanceMembers";

        private sealed class Caller
        {
            public bool HasPermission { get; set; }
        }

        private sealed class CallerAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
        {
            public new const string Scheme = "AcceptanceCaller";

            private readonly Caller _caller;

            public CallerAuthHandler(
                IOptionsMonitor<AuthenticationSchemeOptions> options,
                ILoggerFactory logger,
                UrlEncoder encoder,
                Caller caller)
                : base(options, logger, encoder)
            {
                _caller = caller;
            }

            protected override Task<AuthenticateResult> HandleAuthenticateAsync()
            {
                var identity = new ClaimsIdentity(Scheme);
                identity.AddClaim(new Claim(ClaimTypes.Name, "acceptance-caller"));
                if (_caller.HasPermission)
                {
                    identity.AddClaim(new Claim(Permissions.Posts, Permissions.Posts));
                }
                var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme);
                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
        }
    }
}
