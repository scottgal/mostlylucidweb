using Markdig;

namespace Mostlylucid.Markdig.FetchExtension.Tests;

public class ArticleAppTests
{
    private static string Render(string source) => Markdown.ToHtml(source,
        new MarkdownPipelineBuilder().UseAdvancedExtensions().UseToc().Use<ArticleAppExtension>().Build());

    [Theory]
    [InlineData("app")]
    [InlineData("app-wide")]
    [InlineData("app-side")]
    public void RendersCaptionAndPreservesStandaloneUrl(string layout)
    {
        var html = Render($"[Stock & demand](/interactive/explainers/boba.html?v=2#forecast \"{layout}\")");
        Assert.Contains($"article-app {layout}", html);
        Assert.Contains("title=\"Stock &amp; demand\"", html);
        Assert.Contains("boba.html?v=2&amp;embed=1#forecast", html);
        Assert.Contains("href=\"/interactive/explainers/boba.html?v=2#forecast\"", html);
        Assert.Contains("loading=\"lazy\"", html);
    }

    [Theory]
    [InlineData("https://example.org/other.html")]
    [InlineData("/interactive/explainers/../other.html")]
    [InlineData("/interactive/explainers/%2e%2e/other.html")]
    [InlineData("/other.html")]
    public void DoesNotEmbedOtherUrls(string url) =>
        Assert.DoesNotContain("iframe", Render($"[demo]({url} \"app\")"));

    [Fact]
    public void PlainTextIncludesCaptionWithoutMarkup()
    {
        var pipeline = new MarkdownPipelineBuilder().Use<ArticleAppExtension>().Build();
        var plain = Markdown.ToPlainText("[Compare orders](/interactive/explainers/boba.html \"app\")", pipeline);
        Assert.Equal("Compare orders", plain.Trim());
    }

    [Fact]
    public void InlineLinksAndCodeStayInline()
    {
        var html = Render("See [demo](/interactive/explainers/boba.html \"app\").\n\n`[demo](/interactive/explainers/boba.html \"app\")`");
        Assert.DoesNotContain("iframe", html);
        Assert.Contains("hx-boost=\"false\"", html);
        Assert.Contains("<code>", html);
    }
    [Fact]
    public void BobaUsesAnEncodedFragmentAndRetainsTheDefinitionInText()
    {
        const string source = """"
            ```boba
            model "Café"
            p:Place "<script>"
            ```
            """";
        var html = Render(source);
        Assert.Contains("boba.html?embed=1#boba-", html);
        Assert.DoesNotContain("<script>", html);
        var token = html.Split("#boba-")[1].Split('"')[0].Replace('-', '+').Replace('_', '/');
        var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(token.PadRight((token.Length+3)/4*4, '=')));
        Assert.Equal("model \"Café\"\np:Place \"<script>\"", decoded.Trim().ReplaceLineEndings("\n"));
        Assert.Contains("Café", Markdown.ToPlainText(source, new MarkdownPipelineBuilder().Use<ArticleAppExtension>().Build()));
    }

    [Fact]
    public void LeavesLargeAndUnrelatedFencesAlone()
    {
        Assert.DoesNotContain("iframe", Render("```boba\n"+new string('a', 17000)+"\n```"));
        Assert.DoesNotContain("iframe", Render("```mermaid\na --> b\n```"));
    }
}
