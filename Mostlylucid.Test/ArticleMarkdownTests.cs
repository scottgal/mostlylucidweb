using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mostlylucid.Middleware;
using Mostlylucid.Shared.Config.Markdown;
using Umami.Net;

namespace Mostlylucid.Test;

public class ArticleMarkdownTests
{
    [Theory]
    [InlineData("", false)]
    [InlineData("*/*", false)]
    [InlineData("text/*", false)]
    [InlineData("text/markdown", true)]
    [InlineData("TEXT/Markdown; charset=utf-8", true)]
    [InlineData("text/markdown;q=0,*/*", false)]
    [InlineData("text/html,text/markdown", false)]
    [InlineData("text/markdown,text/html", true)]
    [InlineData("text/markdown;q=0.2,text/html;q=0.9", false)]
    [InlineData("text/html;q=0.2,text/markdown;q=0.9", true)]
    public void AcceptSelectsFormat(string accept, bool expected)
    {
        var request = new DefaultHttpContext().Request;
        if (accept.Length > 0) request.Headers.Accept = accept;
        Assert.Equal(expected, ArticleMarkdown.Preferred(request));
        request.Headers["HX-Request"] = "true";
        Assert.False(ArticleMarkdown.Preferred(request));
    }

    [Fact]
    public async Task LanguageSourceIsReturnedUnmodifiedAsync()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var config = new MarkdownConfig { MarkdownPath = dir.FullName, MarkdownTranslatedPath = dir.FullName };
            const string source = "# Café\r\n\r\n```boba\nexample\n```\n";
            await File.WriteAllTextAsync(Path.Combine(dir.FullName, "example.fr.md"), source);
            await using var stream = ArticleMarkdown.Open(config, "example", "fr")!.FileStream;
            using var reader = new StreamReader(stream);
            Assert.Equal(source, await reader.ReadToEndAsync());
            Assert.Null(ArticleMarkdown.Open(config, "example", "en"));
            Assert.Null(ArticleMarkdown.Open(config, "example", "../fr"));
            Assert.Null(ArticleMarkdown.Open(config, "../example", "fr"));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task CachedMarkdownCountsOncePerGetAndDoesNotLeakRequestDetailsAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddOutputCache(BlogCaching.Configure);
        builder.Services.AddSingleton<BlogPageCache>();
        builder.Services.SetupUmamiClient(new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["Analytics:UmamiPath"] = "https://example.invalid/",
                ["Analytics:WebsiteId"] = Guid.NewGuid().ToString()
            }).Build());
        var collector = new Collector();
        builder.Services.AddHttpClient<UmamiClient>().ConfigurePrimaryHttpMessageHandler(() => collector);
        await using var app = builder.Build();
        app.UseRouting();
        app.UseMiddleware<MarkdownAnalytics>();
        app.UseOutputCache();
        app.Use(BlogCaching.ValidatePages);
        var renders = 0;
        app.MapGet("/blog/post", (HttpContext context) =>
        {
            renders++;
            return ArticleMarkdown.Preferred(context.Request)
                ? Results.Text("# Post", ArticleMarkdown.ContentType)
                : Results.Text("<h1>Post</h1>", "text/html");
        }).WithMetadata(new OutputCacheAttribute { PolicyName = BlogCaching.Post });
        await app.StartAsync();
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
        client.DefaultRequestHeaders.Referrer = new Uri("https://news.example/private?token=redact");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("PrivateAgent/1.0");
        var html = await client.GetAsync("/blog/post");
        Assert.Contains("Accept", html.Headers.Vary);
        client.DefaultRequestHeaders.Accept.ParseAdd("text/markdown");
        var md = await client.GetAsync("/blog/post?token=redact");
        Assert.Equal("# Post", await md.Content.ReadAsStringAsync());
        Assert.Contains("Accept", md.Headers.Vary);
        Assert.NotEqual(html.Headers.ETag, md.Headers.ETag);
        Assert.Equal("# Post", await client.GetStringAsync("/blog/post"));
        client.DefaultRequestHeaders.Add("DNT", "1");
        Assert.Equal("# Post", await client.GetStringAsync("/blog/post"));
        client.DefaultRequestHeaders.Clear();
        Assert.Equal("<h1>Post</h1>", await client.GetStringAsync("/blog/post"));
        Assert.Equal(2, renders);
        await app.StopAsync();
        Assert.Equal(2, collector.Requests.Count);
        foreach (var body in collector.Requests)
        {
            var payload = JsonDocument.Parse(body).RootElement.GetProperty("payload");
            Assert.Equal("markdown-read", payload.GetProperty("name").GetString());
            Assert.Equal("/blog/post", payload.GetProperty("url").GetString());
            Assert.Equal("https://news.example", payload.GetProperty("referrer").GetString());
            Assert.False(payload.TryGetProperty("ip", out _));
            Assert.DoesNotContain("redact", body);
            Assert.DoesNotContain("PrivateAgent", body);
        }
    }

    private sealed class Collector : HttpMessageHandler
    {
        public ConcurrentQueue<string> Requests { get; } = new();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Assert.DoesNotContain("PrivateAgent", request.Headers.UserAgent.ToString());
            Requests.Enqueue(await request.Content!.ReadAsStringAsync(token));
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
