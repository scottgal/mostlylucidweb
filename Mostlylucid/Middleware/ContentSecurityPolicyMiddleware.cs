namespace Mostlylucid.Middleware;

/// <summary>
/// Middleware to add Content Security Policy headers
/// </summary>
public class ContentSecurityPolicyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ContentSecurityPolicyMiddleware> _logger;
    private readonly string _cspHeader;
    private readonly string _loginHeader;

    public ContentSecurityPolicyMiddleware(
        RequestDelegate next,
        ILogger<ContentSecurityPolicyMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;

        // Build CSP from configuration or use defaults
        var umamiPath = configuration["Analytics:UmamiPath"] ?? "";
        var umamiHost = !string.IsNullOrEmpty(umamiPath) ? new Uri(umamiPath).Host : "";

        _cspHeader = BuildCspHeader(umamiHost, false);
        _loginHeader = BuildCspHeader("", true);
    }

    private static string BuildCspHeader(string umamiHost, bool login)
    {
        var analytics = string.IsNullOrEmpty(umamiHost) ? "" : $" https://{umamiHost}";
        var google = login ? " https://accounts.google.com" : "";
        // HTMX can load the project sidebar into any public page.
        var imageHost = login ? google : " https://img.shields.io";
        var directives = new List<string>
        {
            "default-src 'self'",
            // Alpine expressions still need eval on the public site.
            $"script-src 'self' 'unsafe-inline'{(login ? "" : " 'unsafe-eval'")}{analytics}{google}",
            $"style-src 'self' 'unsafe-inline'{google}",
            $"img-src 'self' data: blob:{imageHost}",
            "font-src 'self' data:",
            $"connect-src 'self'{analytics}{google}",
            $"frame-src 'self'{google}",
            "frame-ancestors 'self'",
            $"form-action 'self'{google}",

            // Base URI
            "base-uri 'self'",

            // Object/embed - block plugins
            "object-src 'none'",

            // Upgrade insecure requests in production
            "upgrade-insecure-requests"
        };

        return string.Join("; ", directives);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Don't add CSP to API responses or non-HTML content
        context.Response.OnStarting(() =>
        {
            // Only add CSP header if not already present
            if (!context.Response.Headers.ContainsKey("Content-Security-Policy"))
            {
                var isLogin = HttpMethods.IsGet(context.Request.Method) &&
                              context.Request.Path.Value?.TrimEnd('/').Equals("/login", StringComparison.OrdinalIgnoreCase) == true;
                context.Response.Headers.Append("Content-Security-Policy", isLogin ? _loginHeader : _cspHeader);
            }

            // Also add X-Content-Type-Options to prevent MIME sniffing
            if (!context.Response.Headers.ContainsKey("X-Content-Type-Options"))
            {
                context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
            }

            // X-Frame-Options as backup for older browsers
            if (!context.Response.Headers.ContainsKey("X-Frame-Options"))
            {
                context.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");
            }

            // Referrer policy
            if (!context.Response.Headers.ContainsKey("Referrer-Policy"))
            {
                context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
            }

            return Task.CompletedTask;
        });

        await _next(context);
    }
}

/// <summary>
/// Extension methods for CSP middleware
/// </summary>
public static class ContentSecurityPolicyMiddlewareExtensions
{
    public static IApplicationBuilder UseContentSecurityPolicy(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ContentSecurityPolicyMiddleware>();
    }
}
