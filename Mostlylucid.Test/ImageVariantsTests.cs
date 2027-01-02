using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Mostlylucid.Middleware;
using SkiaSharp;

namespace Mostlylucid.Test;

public sealed class ImageVariantsTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory();
    private readonly PhysicalFileProvider _files;
    private readonly ServiceProvider _services = new ServiceCollection().AddLogging().BuildServiceProvider();
    private readonly ImageVariantCache _cache = new();
    private readonly ImageVariants _middleware;

    public ImageVariantsTests()
    {
        _files = new PhysicalFileProvider(_root.FullName);
        var env = Mock.Of<IWebHostEnvironment>(e => e.WebRootFileProvider == _files);
        _middleware = new ImageVariants(ctx =>
        {
            ctx.Response.StatusCode = 404;
            return Task.CompletedTask;
        }, env, _cache, NullLogger<ImageVariants>.Instance);
        WriteImage(80, 40);
    }

    private void WriteImage(int width, int height)
    {
        using var image = new SKBitmap(width, height);
        image.Erase(SKColors.Blue);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes(Path.Combine(_root.FullName, "photo.png"), data.ToArray());
    }

    private async Task<HttpResponse> RequestAsync(string query, string? tag = null, string method = "GET")
    {
        var context = new DefaultHttpContext { RequestServices = _services };
        context.Request.Method = method;
        context.Request.Path = "/photo.png";
        context.Request.QueryString = new QueryString(query);
        if (tag != null) context.Request.Headers.IfNoneMatch = tag;
        context.Response.Body = new MemoryStream();
        await _middleware.InvokeAsync(context);
        return context.Response;
    }

    [Theory]
    [InlineData("?width=20&format=webp&quality=70", 20, 10, "image/webp")]
    [InlineData("?height=15", 30, 15, "image/png")]
    [InlineData("?width=25&height=25&format=jpg", 25, 25, "image/jpeg")]
    [InlineData("?format=webp&quality=15&v=example", 80, 40, "image/webp")]
    public async Task TransformsExistingUrls(string query, int width, int height, string contentType)
    {
        var response = await RequestAsync(query);
        Assert.Equal(contentType, response.ContentType);
        using var bitmap = SKBitmap.Decode(((MemoryStream)response.Body).ToArray());
        Assert.Equal((width, height), (bitmap.Width, bitmap.Height));
        Assert.True(bitmap.GetPixel(width / 2, height / 2).Blue > 200);
    }

    [Fact]
    public async Task ReusesEquivalentRequestsAndInvalidatesChangedSource()
    {
        var response = await RequestAsync("?width=20");
        var tag = response.Headers.ETag.ToString();
        Assert.NotEmpty(tag);
        Assert.Equal(304, (await RequestAsync("?width=20&v=extra", tag)).StatusCode);
        Assert.Equal(0, (await RequestAsync("?width=20", method: "HEAD")).Body.Length);
        Assert.Equal(200, (await RequestAsync("?width=21", tag)).StatusCode);
        WriteImage(80, 60);
        File.SetLastWriteTimeUtc(Path.Combine(_root.FullName, "photo.png"), DateTime.UtcNow.AddMinutes(-1));
        Assert.Equal(200, (await RequestAsync("?width=20", tag)).StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?v=version")]
    [InlineData("?width=9999999")]
    [InlineData("?height=-2")]
    [InlineData("?width=500&width=100")]
    [InlineData("?format=unrecognised")]
    [InlineData("?quality=101")]
    public async Task LeavesOriginalsAndInvalidRequestsToStaticFiles(string query) =>
        Assert.Equal(404, (await RequestAsync(query)).StatusCode);

    [Fact]
    public async Task CoalescesConcurrentRenders()
    {
        var calls = 0;
        var requests = Enumerable.Range(0, 12).Select(_ => Task.Run(() =>
            _cache.GetAsync("same", () =>
            {
                Interlocked.Increment(ref calls);
                return [1, 2, 3];
            }, CancellationToken.None)));
        await Task.WhenAll(requests);
        Assert.Equal(1, calls);
    }

    public void Dispose()
    {
        _cache.Dispose();
        _services.Dispose();
        _files.Dispose();
        _root.Delete(true);
    }
}
