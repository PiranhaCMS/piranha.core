using System;
using System.IO;
using System.Net.Http;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Piranha.AttributeBuilder;
using Piranha.Data.EF.SQLite;
using Piranha.Extend.Blocks;
using Piranha.Models;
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

        private WebApiTestHost(TestServer server, Caller caller)
        {
            _server = server;
            _caller = caller;
            Client = server.CreateClient();
        }

        /// <summary>Gets the client that calls the host over the in-memory pipe.</summary>
        public HttpClient Client { get; }

        /// <summary>
        /// Starts a host.
        /// </summary>
        /// <param name="allowAnonymousAccess">Whether the Web API serves callers without the API permission.</param>
        /// <param name="callerHasPermission">Whether the calling user holds the post API permission.</param>
        /// <returns>The running host; dispose it to release it.</returns>
        public static WebApiTestHost Start(bool allowAnonymousAccess = true, bool callerHasPermission = false)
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
                        services.AddPiranhaApi(o => o.AllowAnonymousAccess = allowAnonymousAccess);
                        services.AddAuthentication(CallerAuthHandler.Scheme)
                            .AddScheme<AuthenticationSchemeOptions, CallerAuthHandler>(CallerAuthHandler.Scheme, null);
                        services.AddControllers().AddApplicationPart(typeof(PostApiController).Assembly);
                    })
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(e => e.MapControllers());
                    });
                var server = new TestServer(builder);
                EnsureInitialized(server);
                return new WebApiTestHost(server, caller);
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
        /// <returns>The archive id.</returns>
        public Guid CreateArchive(string title)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var site = api.Sites.GetDefaultAsync().GetAwaiter().GetResult();
                var page = AcceptanceArchive.CreateAsync(api).GetAwaiter().GetResult();
                page.Id = Guid.NewGuid();
                page.SiteId = site.Id;
                page.Title = title;
                page.Published = DateTime.Now.AddYears(-10);
                api.Pages.SaveAsync(page).GetAwaiter().GetResult();
                return page.Id;
            }
        }

        /// <summary>
        /// Creates a post in an archive.
        /// </summary>
        /// <param name="archiveId">The archive id.</param>
        /// <param name="title">The post title.</param>
        /// <param name="published">The published date, or null for a draft.</param>
        /// <param name="blockText">The text of a content block, or null for a post without blocks.</param>
        /// <returns>The post id.</returns>
        public Guid CreatePost(Guid archiveId, string title, DateTime? published, string blockText = null)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var post = AcceptancePost.CreateAsync(api).GetAwaiter().GetResult();
                post.Id = Guid.NewGuid();
                post.BlogId = archiveId;
                post.Title = title;
                post.Category = new Taxonomy { Title = "Acceptance" };
                post.Published = published;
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
