using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Microsoft.Extensions.DependencyInjection;
using Mostlylucid.Middleware;
using Mostlylucid.Services;

namespace Mostlylucid.Test;

public sealed class BlogCacheTests
{
    [Fact]
    public void OnlyVersionedBundlesGetImmutableCaching()
    {
        var versions = new Mock<IFileVersionProvider>();
        var version = new string('a', 43);
        versions.Setup(v => v.AddFileVersionToPath(PathString.Empty, "/css/dist/main.css"))
            .Returns("/css/dist/main.css?v=" + version);
        using var services = new ServiceCollection().AddSingleton(versions.Object).BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services };
        context.Request.Path = "/css/dist/main.css";
        Assert.DoesNotContain("immutable", BlogCaching.StaticCacheControl(context, "main.css"));
        context.Request.QueryString = new QueryString("?v=" + new string('b', 43));
        Assert.DoesNotContain("immutable", BlogCaching.StaticCacheControl(context, "main.css"));
        context.Request.QueryString = new QueryString("?v=" + version);
        Assert.Contains("immutable", BlogCaching.StaticCacheControl(context, "main.css"));
        context.Request.Path = "/interactive/explainers/boba.html";
        Assert.Equal("no-cache", BlogCaching.StaticCacheControl(context, "boba.html"));
    }

    [Fact]
    public async Task AnonymousPagesRevalidateAndEditsInvalidateAllVariants()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddOutputCache(BlogCaching.Configure);
        builder.Services.AddSingleton<BlogPageCache>();
        await using var app = builder.Build();
        app.UseRouting();
        app.UseOutputCache();
        app.Use(BlogCaching.ValidatePages);
        var renders = 0;
        string Render() => Interlocked.Increment(ref renders).ToString();
        app.MapGet("/blog/test", Render).WithMetadata(new OutputCacheAttribute { PolicyName = BlogCaching.Post });
        app.MapGet("/", Render).WithMetadata(new OutputCacheAttribute { PolicyName = BlogCaching.Home });
        app.MapGet("/draft", Render);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        app.MapGet("/slow", async () =>
        {
            if (Interlocked.Increment(ref calls) > 1) return "fresh";
            started.SetResult();
            await finish.Task.WaitAsync(TimeSpan.FromSeconds(10));
            return "old";
        }).WithMetadata(new OutputCacheAttribute { PolicyName = BlogCaching.Post });
        await app.StartAsync();
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
        Task<HttpResponseMessage> Read(string path, string? validator = null, string? cookie = null, bool partial = false)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, path);
            if (partial) request.Headers.Add("HX-Request", "true");
            if (validator != null) request.Headers.Add("If-None-Match", validator);
            if (cookie != null) request.Headers.Add("Cookie", cookie);
            return client.SendAsync(request);
        }

        var first = await Read("/blog/test");
        Assert.True(first.Headers.CacheControl?.NoCache);
        var validator = first.Headers.ETag!.ToString();
        var hit = await Read("/blog/test?utm_source=feed", validator, "visitor=123");
        Assert.Equal(HttpStatusCode.NotModified, hit.StatusCode);
        Assert.Equal(1, renders);
        var partial = await Read("/blog/test", validator, partial: true);
        Assert.Equal(HttpStatusCode.OK, partial.StatusCode);
        Assert.NotEqual(validator, partial.Headers.ETag?.ToString());
        Assert.Equal(HttpStatusCode.NotModified,
            (await Read("/blog/test", partial.Headers.ETag!.ToString(), partial: true)).StatusCode);
        var signedIn = await Read("/blog/test", validator, SiteAuthentication.CookieName + "=example");
        Assert.True(signedIn.Headers.CacheControl?.NoStore);
        Assert.Null(signedIn.Headers.ETag);
        var home = await Read("/");
        Assert.Equal(HttpStatusCode.NotModified, (await Read("/", home.Headers.ETag!.ToString())).StatusCode);
        Assert.NotEqual(await client.GetStringAsync("/draft"), await client.GetStringAsync("/draft"));

        var privateRequest = await Read("/blog/test", validator, "SelectedLanguage=invalid-input");
        Assert.True(privateRequest.Headers.CacheControl?.NoStore);
        var slow = client.GetStringAsync("/slow");
        await started.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await app.Services.GetRequiredService<BlogPageCache>().InvalidateAsync();
        finish.SetResult();
        Assert.Equal("old", await slow);
        Assert.Equal("fresh", await client.GetStringAsync("/slow"));
        var updated = await Read("/blog/test", validator);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.NotEqual(validator, updated.Headers.ETag?.ToString());
        Assert.Equal(HttpStatusCode.OK, (await Read("/", home.Headers.ETag.ToString())).StatusCode);
    }
}
