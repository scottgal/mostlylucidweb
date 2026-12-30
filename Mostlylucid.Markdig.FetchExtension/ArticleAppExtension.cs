using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Mostlylucid.Markdig.FetchExtension;

/// <summary>
/// Opt in with a standalone Markdown link titled "app", "app-wide" or "app-side".
/// Inline links to the same local apps bypass boosted navigation.
/// </summary>
public sealed partial class ArticleAppExtension : IMarkdownExtension
{
    [GeneratedRegex(@"\A/interactive/explainers/[A-Za-z0-9_-]+\.html(?:\?[a-zA-Z0-9=_&-]+)?(?:#[a-zA-Z0-9_-]+)?\z")]
    private static partial Regex LocalApp();

    public void Setup(MarkdownPipelineBuilder pipeline)
    {
        pipeline.DocumentProcessed += document =>
        {
            foreach (var link in document.Descendants<LinkInline>())
                if (!link.IsImage && link.Url is { } url && LocalApp().IsMatch(url))
                    link.GetAttributes().AddProperty("hx-boost", "false");

            for (var i = 0; i < document.Count; i++)
            {
                // A URL fragment keeps the model out of the HTTP request. Large
                // definitions remain ordinary code blocks for the full editor.
                if (document[i] is FencedCodeBlock { Info: "boba" } fence)
                {
                    var definition = fence.Lines.ToString();
                    if (!string.IsNullOrWhiteSpace(definition) && Encoding.UTF8.GetByteCount(definition) <= 16384)
                    {
                        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(definition))
                            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
                        document[i] = new AppBlock("/interactive/explainers/boba.html#boba-" + token,
                            "Interactive Boba diagram", "app-wide", definition);
                    }
                    continue;
                }
                if (document[i] is not ParagraphBlock { Inline.FirstChild: LinkInline link } ||
                    link.NextSibling != null || link.IsImage ||
                    link.Title is not ("app" or "app-wide" or "app-side") ||
                    link.Url is not { } url || !LocalApp().IsMatch(url) ||
                    link.FirstChild is not LiteralInline { NextSibling: null } text) continue;

                var caption = text.Content.ToString().Trim();
                if (caption.Length > 0) document[i] = new AppBlock(url, caption, link.Title);
            }
        };
    }

    public void Setup(MarkdownPipeline pipeline, IMarkdownRenderer renderer)
    {
        if (renderer is HtmlRenderer html)
            html.ObjectRenderers.Insert(0, new AppRenderer());
    }

    private sealed class AppBlock(string url, string caption, string layout, string? source = null) : LeafBlock(null)
    {
        public string Url { get; } = url;
        public string Caption { get; } = caption;
        public string Layout { get; } = layout;
        public string? Source { get; } = source;
    }

    private sealed class AppRenderer : HtmlObjectRenderer<AppBlock>
    {
        protected override void Write(HtmlRenderer renderer, AppBlock block)
        {
            if (!renderer.EnableHtmlForBlock)
            {
                renderer.WriteLine(block.Source ?? block.Caption);
                return;
            }
            var src = WebUtility.HtmlEncode(block.Url);
            var caption = WebUtility.HtmlEncode(block.Caption);
            var parts = block.Url.Split('#', 2);
            var separator = parts[0].Contains('?') ? "&" : "?";
            var fragment = parts.Length == 2 ? "#" + parts[1] : "";
            var embed = WebUtility.HtmlEncode($"{parts[0]}{separator}embed=1{fragment}");
            renderer.WriteLine($"""
                <figure class="article-app {block.Layout}" hx-boost="false">
                <iframe class="article-explainer" src="{embed}" title="{caption}" loading="lazy" width="100%" height="660" allowfullscreen></iframe>
                <figcaption>{caption} <a href="{src}" target="_blank" rel="noopener">Open in a new tab ↗</a></figcaption>
                </figure>
                """);
        }
    }
}
