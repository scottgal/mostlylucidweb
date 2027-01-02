using Microsoft.AspNetCore.Mvc;
using Mostlylucid.Shared.Config.Markdown;

namespace Mostlylucid.Middleware;

public static class ArticleMarkdown
{
    public const string ContentType = "text/markdown; charset=utf-8";

    // Only an explicit request opts in. Wildcards are common in ordinary browser requests.
    public static bool Preferred(HttpRequest request)
    {
        if (request.Headers["HX-Request"] == "true") return false;

        var markdown = false;
        var best = 0d;
        foreach (var range in request.GetTypedHeaders().Accept)
        {
            var type = range.MediaType.Value;
            var isMarkdown = string.Equals(type, "text/markdown", StringComparison.OrdinalIgnoreCase);
            if (!isMarkdown && !string.Equals(type, "text/html", StringComparison.OrdinalIgnoreCase)) continue;
            var quality = range.Quality ?? 1;
            // Keep the first supported type on equal weights.
            if (quality <= best) continue;
            best = quality;
            markdown = isMarkdown;
        }
        return markdown;
    }

    // Use the same bytes as the Raw button, including front matter and fenced diagrams.
    // Never interpret either path component as a directory.
    public static FileStreamResult? Open(MarkdownConfig config, string slug, string language)
    {
        if (slug.Length == 0 || !slug.All(c => char.IsAsciiLetterOrDigit(c) || c == '-') ||
            language.Length is < 2 or > 8 || !language.All(char.IsAsciiLetter)) return null;

        var path = language == "en"
            ? Path.Combine(config.MarkdownPath, $"{slug}.md")
            : Path.Combine(config.MarkdownTranslatedPath, $"{slug}.{language}.md");
        try
        {
            return new FileStreamResult(new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete), ContentType);
        }
        catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }
}
