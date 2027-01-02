namespace Mostlylucid.Middleware;

// Run outside the output cache so a cached article counts just like a fresh one.
public sealed class MarkdownAnalytics(RequestDelegate next, UmamiBackgroundSender sender)
{
    public async Task InvokeAsync(HttpContext context)
    {
        await next(context);
        var request = context.Request;
        if (!HttpMethods.IsGet(request.Method) || context.Response.StatusCode != StatusCodes.Status200OK ||
            context.RequestAborted.IsCancellationRequested || request.Headers["DNT"] == "1" ||
            request.Headers["Sec-GPC"] == "1" ||
            !string.Equals(context.Response.ContentType, ArticleMarkdown.ContentType, StringComparison.OrdinalIgnoreCase))
            return;

        if (!request.Path.StartsWithSegments("/blog") && !request.Path.StartsWithSegments("/api/raw")) return;
        var host = request.Host.Host;
        string? origin = null;
        if (Uri.TryCreate(request.Headers.Referer.ToString(), UriKind.Absolute, out var source) &&
            source.Scheme is "https" or "http" && !source.Host.Equals(host, StringComparison.OrdinalIgnoreCase))
            origin = source.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped);

        sender.TryTrackServerEvent("markdown-read", host, request.Path.Value!, origin);
    }
}
