using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;
using SkiaSharp;

namespace Mostlylucid.Middleware;

// Only the transformations used by the site's article and thumbnail URLs.
// Leave originals, SVGs and animations to the existing static file middleware.
public sealed class ImageVariants(RequestDelegate next, IWebHostEnvironment environment,
    ImageVariantCache cache, ILogger<ImageVariants> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var path = request.Path.Value ?? "";
        if ((!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method)) ||
            !request.QueryString.HasValue || !Transform.TryParse(path, request.Query, out var transform))
        {
            await next(context);
            return;
        }

        var file = environment.WebRootFileProvider.GetFileInfo(path);
        if (file.Exists && !file.IsDirectory && file.Length is > 0 and <= 32 * 1024 * 1024)
        {
            var key = (path, file.Length, file.LastModified, transform);
            ImageVariantCache.Entry? variant = null;
            try
            {
                variant = await cache.GetAsync(key, () => transform.Render(file), context.RequestAborted);
            }
            catch (IOException ex)
            {
                logger.LogWarning(ex, "Failed to read image {Path}", path);
            }

            if (variant != null)
            {
                context.Response.Headers.CacheControl = BlogCaching.StaticCacheControl(context, file.Name);
                await Results.File(variant.Bytes, transform.ContentType, lastModified: file.LastModified,
                    entityTag: variant.Tag).ExecuteAsync(context);
                return;
            }
        }

        await next(context);
    }

    private readonly record struct Transform(int Width, int Height, int Quality, SKEncodedImageFormat Format)
    {
        public string ContentType => Format switch
        {
            SKEncodedImageFormat.Webp => "image/webp",
            SKEncodedImageFormat.Png => "image/png",
            _ => "image/jpeg"
        };

        public static bool TryParse(string path, IQueryCollection query, out Transform transform)
        {
            transform = default;
            var extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp") ||
                !(query.ContainsKey("width") || query.ContainsKey("height") ||
                  query.ContainsKey("format") || query.ContainsKey("quality"))) return false;

            var width = 0;
            var height = 0;
            var quality = 85;
            if (query.TryGetValue("width", out var w) && (!int.TryParse(w, out width) || width is < 1 or > 4096) ||
                query.TryGetValue("height", out var h) && (!int.TryParse(h, out height) || height is < 1 or > 4096) ||
                query.TryGetValue("quality", out var q) && (!int.TryParse(q, out quality) || quality is < 1 or > 100))
                return false;

            var format = query.TryGetValue("format", out var f) ? f.ToString().ToLowerInvariant() : extension[1..];
            if (format is not ("png" or "jpeg" or "jpg" or "webp")) return false;
            transform = new(width, height, quality, format switch
            {
                "webp" => SKEncodedImageFormat.Webp,
                "png" => SKEncodedImageFormat.Png,
                _ => SKEncodedImageFormat.Jpeg
            });
            return true;
        }

        public byte[]? Render(IFileInfo file)
        {
            using var stream = file.CreateReadStream();
            using var codec = SKCodec.Create(stream);
            if (codec == null) return null;
            var w = codec.Info.Width;
            var h = codec.Info.Height;
            if (w <= 0 || h <= 0 || (long)w * h > 24_000_000 || codec.FrameCount > 1) return null;

            // One dimension preserves aspect ratio. Two specify a centre crop.
            var width = Width > 0 ? Width : Height == 0 ? w : Math.Max(1, (int)Math.Round((double)Height * w / h));
            var height = Height > 0 ? Height : Width == 0 ? h : Math.Max(1, (int)Math.Round((double)Width * h / w));
            if ((long)width * height > 12_000_000 || width > 8192 || height > 8192) return null;

            using var source = SKBitmap.Decode(codec);
            if (source == null) return null;
            using var target = new SKBitmap(width, height);
            using var canvas = new SKCanvas(target);
            canvas.Clear(Format == SKEncodedImageFormat.Jpeg ? SKColors.White : SKColors.Transparent);
            using var image = SKImage.FromBitmap(source);
            var scale = Math.Max((float)width / w, (float)height / h);
            var x = (width - w * scale) / 2;
            var y = (height - h * scale) / 2;
            canvas.DrawImage(image, new SKRect(x, y, width - x, height - y), new SKSamplingOptions(SKFilterMode.Linear));
            using var data = target.Encode(Format, Quality);
            return data?.ToArray();
        }
    }
}

// Keep encoded bytes only. A single decoder bounds peak native memory on the CPU host.
// Recheck after waiting so a burst of identical requests only renders once.
public sealed class ImageVariantCache : IDisposable
{
    public sealed record Entry(byte[] Bytes, EntityTagHeaderValue Tag);
    private readonly MemoryCache _cache = new(new MemoryCacheOptions { SizeLimit = 48 * 1024 * 1024 });
    private readonly SemaphoreSlim _decoder = new(1, 1);

    public async Task<Entry?> GetAsync(object key, Func<byte[]?> render, CancellationToken token)
    {
        if (_cache.TryGetValue(key, out Entry? entry)) return entry;
        await _decoder.WaitAsync(token);
        try
        {
            if (_cache.TryGetValue(key, out entry)) return entry;
            var bytes = render();
            if (bytes == null) return null;
            entry = new Entry(bytes, new EntityTagHeaderValue($"\"{Guid.NewGuid():N}\""));
            return _cache.Set(key, entry, new MemoryCacheEntryOptions()
                .SetSize(bytes.Length + 512).SetSlidingExpiration(TimeSpan.FromHours(1)));
        }
        finally
        {
            _decoder.Release();
        }
    }

    public void Dispose()
    {
        _decoder.Dispose();
        _cache.Dispose();
    }
}
