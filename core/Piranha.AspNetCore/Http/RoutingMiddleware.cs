/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Piranha.AspNetCore.Services;
using Piranha.Models;

namespace Piranha.AspNetCore.Http;

/// <summary>
/// The main application middleware.
/// </summary>
public class RoutingMiddleware : MiddlewareBase
{
    private readonly RoutingOptions _options;

    /// <summary>
    /// Creates a new middleware instance.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline</param>
    /// <param name="options">The current routing options</param>
    /// <param name="factory">The logger factory</param>
    public RoutingMiddleware(RequestDelegate next, IOptions<RoutingOptions> options, ILoggerFactory factory = null) : base(next, factory)
    {
        _options = options.Value;
    }

    /// <summary>
    /// Invokes the middleware.
    /// </summary>
    /// <param name="context">The current http context</param>
    /// <param name="api">The current api</param>
    /// <param name="service">The application service</param>
    /// <returns>An async task</returns>
    public override async Task Invoke(HttpContext context, IApi api, IApplicationService service)
    {
        var appConfig = new Config(api);

        if (!IsHandled(context) && !IsManagerRequest(context.Request.Path.Value))
        {
            var url = context.Request.Path.HasValue ? context.Request.Path.Value : "";
            var segments = !string.IsNullOrEmpty(url) ? url.Substring(1).Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries) : new string[] { };
            int pos = 0;

            _logger?.LogDebug($"Url: [{ url }]");

            //
            // 1: Store raw url & request information
            //
            service.Request.Url = context.Request.Path.Value;
            service.Request.Host = context.Request.Host.Host;
            service.Request.Port = context.Request.Host.Port;
            service.Request.Scheme = context.Request.Scheme;

            //
            // 2: Get the current site
            //
            Site site = null;

            var hostname = context.Request.Host.Host;

            if (_options.UseSiteRouting)
            {
                // Try to get the requested site by hostname & prefix
                if (segments.Length > 0)
                {
                    var prefixedHostname = $"{hostname}/{segments[0]}";
                    site = await api.Sites.GetByHostnameAsync(prefixedHostname)
                        .ConfigureAwait(false);

                    if (site != null)
                    {
                        context.Request.Path = "/" + string.Join("/", segments.Skip(1));
                        hostname = prefixedHostname;
                        pos = 1;
                    }
                }

                // Try to get the requested site by hostname
                if (site == null)
                {
                    site = await api.Sites.GetByHostnameAsync(context.Request.Host.Host)
                        .ConfigureAwait(false);
                }
            }

            // If we didn't find the site, get the default site
            if (site == null)
            {
                site = await api.Sites.GetDefaultAsync()
                    .ConfigureAwait(false);
            }

            if (site != null)
            {
                // Get the selected language
                var language = await api.Languages.GetByIdAsync(site.LanguageId)
                    .ConfigureAwait(false);

                // Update application service
                service.Site.Id = site.Id;
                service.Site.Culture = language?.Culture;
                service.Site.Sitemap = await api.Sites.GetSitemapAsync(site.Id);

                // Set preferred hostname & prefix
                var siteHost = GetMatchingHost(site, hostname);
                service.Site.Host = siteHost[0];
                service.Site.SitePrefix = siteHost[1];

                // Set site description
                service.Site.Description.Title = site.Title;
                service.Site.Description.Body = site.Description;
                service.Site.Description.Logo = site.Logo;

                // Default to the request hostname
                if (string.IsNullOrEmpty(service.Site.Host))
                {
                    service.Site.Host = context.Request.Host.Host;
                }

                // Set current culture if specified in site
                if (!string.IsNullOrEmpty(service.Site.Culture))
                {
                    var cultureInfo = new CultureInfo(service.Site.Culture);
                    CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = cultureInfo;
                }
            }
            else
            {
                // There's no sites available, let the application finish
                await _next.Invoke(context);
                return;
            }

            //
            // Check if we shouldn't handle empty requests for start page
            //
            if (segments.Length <= pos && !_options.UseStartpageRouting)
            {
                await _next.Invoke(context);
                return;
            }

            //
            // 3: Check for alias
            //
            if (_options.UseAliasRouting && segments.Length > pos)
            {
                var alias = await api.Aliases.GetByAliasUrlAsync($"/{ string.Join("/", segments.Subset(pos)) }", service.Site.Id);

                if (alias != null)
                {
                    context.Response.Redirect(alias.RedirectUrl, alias.Type == RedirectType.Permanent);
                    return;
                }
            }

            //
            // 4: Get the current page
            //
            PageBase page = null;
            PageType pageType = null;

            if (segments.Length > pos)
            {
                // Scan for the most unique slug
                for (var n = segments.Length; n > pos; n--)
                {
                    var slug = string.Join("/", segments.Subset(pos, n - pos));
                    page = await api.Pages.GetBySlugAsync<PageBase>(slug, site.Id)
                        .ConfigureAwait(false);

                    if (page != null)
                    {
                        pos = n;
                        break;
                    }
                }
            }
            else
            {
                page = await api.Pages.GetStartpageAsync<PageBase>(site.Id)
                    .ConfigureAwait(false);
            }

            if (page != null)
            {
                if (!page.IsPublished)
                {
                    // If the page isn't published, and this isn't a request for a draft, skip the request
                    if (!context.Request.Query.ContainsKey("draft") || context.Request.Query["draft"] != "true")
                    {
                        await _next.Invoke(context);
                        return;
                    }
                }

                pageType = App.PageTypes.GetById(page.TypeId);
                service.PageId = page.Id;

                // Only cache published pages
                if (page.IsPublished)
                {
                    service.CurrentPage = page;
                }
            }

            //
            // 5: Get the current post
            //
            PostBase post = null;

            if (_options.UsePostRouting)
            {
                if (page != null && pageType.IsArchive && segments.Length > pos)
                {
                    post = await api.Posts.GetBySlugAsync<PostBase>(page.Id, segments[pos])
                        .ConfigureAwait(false);

                    if (post != null)
                    {
                        pos++;
                    }
                }

                if (post != null)
                {
                    App.PostTypes.GetById(post.TypeId);

                    // Only cache published posts
                    if (post.IsPublished)
                    {
                        service.CurrentPost = post;
                    }
                }
            }

            _logger?.LogDebug($"Found Site: [{ site.Id }]");
            if (page != null)
            {
                _logger?.LogDebug($"Found Page: [{ page.Id }]");
            }

            if (post != null)
            {
                _logger?.LogDebug($"Found Post: [{ post.Id }]");
            }

            //
            // 6: Route request
            //
            var route = new StringBuilder();
            var query = new StringBuilder();

            if (post != null)
            {
                if (string.IsNullOrWhiteSpace(post.RedirectUrl))
                {
                    // Handle HTTP caching
                    if (HandleCache(context, site, post, appConfig.CacheExpiresPosts))
                    {
                        // Client has latest version
                        return;
                    }

                    route.Append(post.Route ?? "/post");
                    for (var n = pos; n < segments.Length; n++)
                    {
                        route.Append("/");
                        route.Append(segments[n]);
                    }

                    query.Append("id=");
                    query.Append(post.Id);
                }
                else
                {
                    _logger?.LogDebug($"Setting redirect: [{ post.RedirectUrl }]");

                    context.Response.Redirect(post.RedirectUrl, post.RedirectType == RedirectType.Permanent);
                    return;
                }
            }
            else if (page != null && _options.UsePageRouting)
            {
                if (string.IsNullOrWhiteSpace(page.RedirectUrl))
                {
                    route.Append(page.Route ?? (pageType.IsArchive ? "/archive" : "/page"));

                    // Set the basic query
                    query.Append("id=");
                    query.Append(page.Id);

                    if (!page.ParentId.HasValue && page.SortOrder == 0)
                    {
                        query.Append("&startpage=true");
                    }

                    if (!pageType.IsArchive || !_options.UseArchiveRouting)
                    {
                        if (HandleCache(context, site, page, appConfig.CacheExpiresPages))
                        {
                            // Client has latest version.
                            return;
                        }

                        // This is a regular page, append trailing segments
                        for (var n = pos; n < segments.Length; n++)
                        {
                            route.Append("/");
                            route.Append(segments[n]);
                        }
                    }
                    else if (post == null && _options.UseFeedRouting && IsFeedRequest(context, segments, pos))
                    {
                        // This is a request for the archive's RSS feed, which is
                        // never served for an unpublished archive (draft preview)
                        if (!page.IsPublished)
                        {
                            await _next.Invoke(context);
                            return;
                        }

                        var auth = context.RequestServices.GetService<IAuthorizationService>();

                        if (!await IsAuthorizedAsync(auth, context.User, page.Permissions).ConfigureAwait(false))
                        {
                            context.Response.StatusCode = 401;
                            return;
                        }

                        var prefix = service.Site.SitePrefix != null ? $"/{ service.Site.SitePrefix }" : "";
                        var baseUrl = context.Request.Scheme + "://" + context.Request.Host.Host
                            + (context.Request.Host.Port.HasValue ? $":{ context.Request.Host.Port }" : "") + prefix;
                        var posts = await api.Posts.GetPublishedAsync<PostInfo>(page.Id, 0, ArchiveFeed.MaxItems)
                            .ConfigureAwait(false);
                        var visible = new List<PostInfo>();
                        foreach (var p in posts)
                        {
                            if (await IsAuthorizedAsync(auth, context.User, p.Permissions).ConfigureAwait(false))
                            {
                                visible.Add(p);
                            }
                        }
                        var feed = ArchiveFeed.Build(page, visible, baseUrl);

                        using var stream = new MemoryStream();
                        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false) }))
                        {
                            feed.Save(writer);
                        }

                        context.Response.StatusCode = 200;
                        context.Response.ContentType = ArchiveFeed.ContentType;
                        context.Response.ContentLength = stream.Length;

                        if (!HttpMethods.IsHead(context.Request.Method))
                        {
                            stream.Position = 0;
                            await stream.CopyToAsync(context.Response.Body).ConfigureAwait(false);
                        }
                        return;
                    }
                    else if (post == null)
                    {
                        // This is an archive, check for archive params
                        int? year = null;
                        bool foundCategory = false;
                        bool foundTag = false;
                        bool foundPage = false;

                        // Set when a segment is not part of a valid archive parameter
                        // form; the request is then not routed, so the host answers 404
                        bool unknown = false;
                        bool seenCategory = false;
                        bool seenTag = false;
                        bool foundMonth = false;
                        // With feed routing off, a lone "rss" keeps falling through to the archive
                        bool lenientRss = !_options.UseFeedRouting && IsFeedRequest(context, segments, pos);

                        for (var n = pos; n < segments.Length; n++)
                        {
                            // A segment read as a category or tag slug is never an unknown segment
                            bool slug = foundCategory || foundTag;

                            if (segments[n] == "category" && !foundPage)
                            {
                                // A repeated keyword, or one right after a pending keyword, is unknown
                                unknown |= seenCategory || foundCategory || foundTag;
                                seenCategory = true;
                                foundCategory = true;
                                continue;
                            }

                            if (segments[n] == "tag" && !foundPage && !foundCategory)
                            {
                                unknown |= seenTag || foundTag;
                                seenTag = true;
                                foundTag = true;
                                continue;
                            }

                            if (segments[n] == "page")
                            {
                                // "page" with a keyword still waiting for its value is unknown
                                unknown |= foundCategory || foundTag || foundPage;
                                foundPage = true;
                                continue;
                            }

                            if (foundCategory)
                            {
                                try
                                {
                                    var categoryId = (await api.Posts.GetCategoryBySlugAsync(page.Id, segments[n]).ConfigureAwait(false))?.Id;

                                    if (categoryId.HasValue)
                                    {
                                        query.Append("&category=");
                                        query.Append(categoryId);
                                    }
                                    else
                                    {
                                        unknown = true;
                                    }
                                }
                                finally
                                {
                                    foundCategory = false;
                                }
                            }

                            if (foundTag)
                            {
                                try
                                {
                                    var tagId = (await api.Posts.GetTagBySlugAsync(page.Id, segments[n]).ConfigureAwait(false))?.Id;

                                    if (tagId.HasValue)
                                    {
                                        query.Append("&tag=");
                                        query.Append(tagId);
                                    }
                                    else
                                    {
                                        unknown = true;
                                    }
                                }
                                finally
                                {
                                    foundTag = false;
                                }
                            }

                            if (foundPage)
                            {
                                try
                                {
                                    var pageNum = Convert.ToInt32(segments[n]);
                                    query.Append("&page=");
                                    query.Append(pageNum);
                                    query.Append("&pagenum=");
                                    query.Append(pageNum);
                                }
                                catch
                                {
                                    // Malformed page number
                                    unknown = true;
                                }
                                // Page number should always be last, anything after it is unknown
                                unknown |= n < segments.Length - 1;
                                foundPage = false;
                                break;
                            }

                            if (!year.HasValue)
                            {
                                try
                                {
                                    year = Convert.ToInt32(segments[n]);

                                    if (year.Value > DateTime.Now.Year)
                                    {
                                        year = DateTime.Now.Year;
                                    }
                                    query.Append("&year=");
                                    query.Append(year);
                                }
                                catch
                                {
                                    // Not a year (the slug of a category or tag was read above)
                                    unknown |= !slug && !lenientRss;
                                }
                            }
                            else
                            {
                                try
                                {
                                    // A third number after year and month is unknown
                                    unknown |= foundMonth && !slug;
                                    foundMonth = true;
                                    var month = Math.Max(Math.Min(Convert.ToInt32(segments[n]), 12), 1);
                                    query.Append("&month=");
                                    query.Append(month);
                                }
                                catch
                                {
                                    // Not a month (the slug of a category or tag was read above)
                                    unknown |= !slug;
                                }
                            }
                        }

                        // A keyword still waiting for its value at the end is unknown too
                        unknown |= foundCategory || foundTag || foundPage;

                        if (unknown)
                        {
                            // Not a valid archive url: leave the request unrouted so the host answers 404
                            await _next.Invoke(context);
                            return;
                        }
                    }
                }
                else
                {
                    _logger?.LogDebug($"Setting redirect: [{ page.RedirectUrl }]");

                    context.Response.Redirect(page.RedirectUrl, page.RedirectType == RedirectType.Permanent);
                    return;
                }
            }

            if (route.Length > 0)
            {
                var strRoute = route.ToString();
                var strQuery = query.ToString();

                _logger?.LogDebug($"Setting Route: [{ strRoute }?{ strQuery }]");

                context.Request.Path = new PathString(strRoute);
                if (context.Request.QueryString.HasValue)
                {
                    context.Request.QueryString =
                        new QueryString(context.Request.QueryString.Value + "&" + strQuery);
                }
                else {
                    context.Request.QueryString =
                        new QueryString("?" + strQuery);
                }
            }
        }
        await _next.Invoke(context);
    }

    /// <summary>
    /// Checks the user against the public permissions of a content item, the
    /// same way the model loader does when it loads a page or post.
    /// </summary>
    private static async Task<bool> IsAuthorizedAsync(IAuthorizationService auth, System.Security.Claims.ClaimsPrincipal user, IList<string> permissions)
    {
        if (permissions == null || permissions.Count == 0)
        {
            return true;
        }

        var currentPermissions = App.Permissions.GetPublicPermissions().Select(p => p.Name);

        foreach (var permission in permissions)
        {
            if (!currentPermissions.Contains(permission))
            {
                continue;
            }

            if (auth == null || !(await auth.AuthorizeAsync(user, permission).ConfigureAwait(false)).Succeeded)
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Checks if the request is a GET or HEAD request for the feed
    /// of the archive, i.e. the only segment after it is "rss".
    /// </summary>
    /// <param name="context">The current http context</param>
    /// <param name="segments">The url segments</param>
    /// <param name="pos">The position after the archive</param>
    /// <returns>If this is a feed request</returns>
    private static bool IsFeedRequest(HttpContext context, string[] segments, int pos)
    {
        return (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
            && segments.Length == pos + 1
            && string.Equals(segments[pos], "rss", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Handles HTTP Caching Headers and checks if the client has the
    /// latest version in cache.
    /// </summary>
    /// <param name="context">The HTTP Cache</param>
    /// <param name="site">The current site</param>
    /// <param name="content">The current content</param>
    /// <param name="expires">How many minutes the cache should be valid</param>
    /// <returns>If the client has the latest version</returns>
    public bool HandleCache(HttpContext context, Site site, RoutedContentBase content, int expires)
    {
        var headers = context.Response.GetTypedHeaders();

        if (expires > 0 && content.Published.HasValue)
        {
            _logger?.LogDebug($"Setting HTTP Cache for [{ content.Slug }]");

            var lastModified = !site.ContentLastModified.HasValue || content.LastModified > site.ContentLastModified
                ? content.LastModified : site.ContentLastModified.Value;
            var etag = Utils.GenerateETag(content.Id.ToString(), lastModified);

            headers.CacheControl = new CacheControlHeaderValue
            {
                Public = true,
                MaxAge = TimeSpan.FromMinutes(expires),
            };
            headers.ETag = new EntityTagHeaderValue(etag);
            headers.LastModified = lastModified;

            if (HttpCaching.IsCached(context, etag, lastModified))
            {
                _logger?.LogInformation("Client has current version. Setting NotModified");
                context.Response.StatusCode = 304;

                return true;
            }
        }
        else
        {
            _logger?.LogDebug($"Setting HTTP NoCache for [{ content.Slug }]");

            headers.CacheControl = new CacheControlHeaderValue
            {
                NoCache = true
            };
        }
        return false;
    }

    /// <summary>
    /// Gets the matching hostname.
    /// </summary>
    /// <param name="site">The site</param>
    /// <param name="hostname">The requested host</param>
    /// <returns>The hostname split into host and prefix</returns>
    private string[] GetMatchingHost(Site site, string hostname)
    {
        var result = new string[2];

        if (!string.IsNullOrEmpty(site.Hostnames))
        {
            foreach (var host in site.Hostnames.Split(","))
            {
                if (host.Trim().ToLower() == hostname)
                {
                    var segments = host.Split("/", StringSplitOptions.RemoveEmptyEntries);

                    result[0] = segments[0];
                    result[1] = segments.Length > 1 ? segments[1] : null;

                    break;
                }
            }
        }
        return result;
    }
}
