using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Mostlylucid.Blog;
using Mostlylucid.Services;

namespace Mostlylucid.Middleware;

// Tag eviction clears stored entries. A render already in progress may still finish
// afterwards, so give readers a fresh key as soon as a write commits.
public sealed class BlogPageCache(IOutputCacheStore store)
{
    private long _revision;
    public string Revision => Volatile.Read(ref _revision).ToString(System.Globalization.CultureInfo.InvariantCulture);

    public void Advance() => Interlocked.Increment(ref _revision);

    public ValueTask InvalidateAsync(string tag = "blog")
    {
        Advance();
        return store.EvictByTagAsync(tag, CancellationToken.None);
    }
}

public static class BlogCaching
{
    public const string Post = "BlogPost";
    public const string Listing = "BlogList";
    public const string Home = "BlogHome";

    public static void Configure(OutputCacheOptions options)
    {
        options.MaximumBodySize = 2 * 1024 * 1024;
        options.SizeLimit = 100 * 1024 * 1024;
        // Opt in explicitly. A base policy also caches unrelated anonymous GETs such as drafts.
        static OutputCachePolicyBuilder Pages(OutputCachePolicyBuilder builder) => builder
            .Tag("blog", SiteContentService.OutputCacheTag)
            .SetVaryByHeader("HX-Request")
            .VaryByValue(ctx => new("revision", ctx.RequestServices.GetRequiredService<BlogPageCache>().Revision))
            .VaryByValue(ctx => new("language-cookie", ctx.Request.Cookies["SelectedLanguage"] ?? "en"))
            .With(ctx => CanShare(ctx.HttpContext));

        options.AddPolicy(Post, b => Pages(b)
            // Bound cache cardinality even when clients send different Accept lists.
            .VaryByValue(ctx => new("representation", ArticleMarkdown.Preferred(ctx.Request) ? "md" : "html"))
            .SetVaryByQuery("language")
            .Expire(TimeSpan.FromMinutes(30)));
        // Keep a short backstop for scheduled publishing, which need not change a file.
        options.AddPolicy(Listing, b => Pages(b)
            .SetVaryByQuery("page", "pageSize", "startDate", "endDate", "language", "orderBy",
                "orderDir", "order", "category", "year", "month")
            .Expire(TimeSpan.FromMinutes(5)));
        options.AddPolicy(Home, b => Pages(b)
            .SetVaryByHeader("HX-Request", "HX-Target", "pagerequest", "homerequest")
            .SetVaryByQuery("page", "pageSize", "startDate", "endDate", "language", "orderBy",
                "orderDir", "order", "category")
            .Expire(TimeSpan.FromMinutes(5)));
    }

    private static bool CanShare(HttpContext context)
    {
        var request = context.Request;
        if (context.User.Identity?.IsAuthenticated == true || request.Headers.ContainsKey("Authorization") ||
            request.Cookies.ContainsKey(SiteAuthentication.CookieName)) return false;

        // Unusual inputs still reach MVC, but cannot occupy output-cache slots.
        var language = request.Cookies["SelectedLanguage"];
        return (language == null || (language.Length is >= 2 and <= 8 && language.All(char.IsAsciiLetter))) &&
               (request.QueryString.Value?.Length ?? 0) <= 512 &&
               request.Headers["HX-Request"].ToString() is "" or "true" or "false" &&
               request.Headers["HX-Target"].ToString().Length <= 64 &&
               request.Headers["pagerequest"].ToString().Length <= 8 &&
               request.Headers["homerequest"].ToString().Length <= 8;
    }

    // Inside OutputCache, so this runs only on misses. A validator belongs to one
    // rendered variant and expires with it, including on a Markdown watcher eviction.
    public static Task ValidatePages(HttpContext context, RequestDelegate next)
    {
        var policy = context.GetEndpoint()?.Metadata.GetMetadata<OutputCacheAttribute>()?.PolicyName;
        if (policy is Post or Listing or Home)
        {
            var headers = context.Response.Headers;
            if (!CanShare(context))
                headers.CacheControl = "private, no-store";
            else
            {
                headers.CacheControl = "private, no-cache";
                headers.ETag = $"W/\"{Guid.NewGuid():N}\"";
            }
            headers.Append("Vary", "HX-Request");
            if (policy == Post) headers.Append("Vary", "Accept");
            if (policy == Home) headers.Append("Vary", "HX-Target, pagerequest, homerequest");
        }
        return next(context);
    }

    public static string StaticCacheControl(HttpContext context, string name)
    {
        var request = context.Request;
        var path = request.Path;
        if (path.StartsWithSegments("/resumes") || path.StartsWithSegments("/interactive/explainers"))
            return "no-cache";

        // Only immutable when the URL really identifies these bytes. Arbitrary ?v=
        // strings and stale HTML pointing to older bundles must not pin the wrong file.
        if (path.StartsWithSegments("/js/dist") || path.StartsWithSegments("/css/dist") ||
            path.StartsWithSegments("/fonts") || path.StartsWithSegments("/img"))
        {
            if (name.Split('.') is [.., var hash, _] && hash.Length == 20 && hash.All(Uri.IsHexDigit))
                return "public, max-age=31536000, immutable";
            if (request.Query["v"].ToString() is { Length: 43 } version &&
                context.RequestServices.GetRequiredService<IFileVersionProvider>()
                    .AddFileVersionToPath(request.PathBase, path.Value!) == $"{path}?v={version}")
                return "public, max-age=31536000, immutable";
        }
        return "public, max-age=604800";
    }
}
