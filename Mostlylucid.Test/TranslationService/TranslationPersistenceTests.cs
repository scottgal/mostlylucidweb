using Microsoft.Extensions.Logging.Abstractions;
using Mostlylucid.Blog.Markdown;
using Mostlylucid.MarkdownTranslator;
using Mostlylucid.Shared.Config.Markdown;

namespace Mostlylucid.Test.TranslationService;

public sealed class TranslationPersistenceTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory();

    [Fact]
    public async Task FailedUpdateRemainsPendingAndReceiptTracksOnlyTheTranslatedVersion()
    {
        var file = Path.Combine(_root.FullName, "example.md");
        var output = Path.Combine(_root.FullName, "example.fr.md");
        var service = new MarkdownBlogViewService(new MarkdownConfig { MarkdownTranslatedPath = _root.FullName },
            NullLogger<MarkdownBlogViewService>.Instance);
        var marker = Path.Combine(_root.FullName, "example.fr.hash");
        await File.WriteAllTextAsync(file, "new");
        await File.WriteAllTextAsync(output, "ancien");
        await FileHashHelper.RecordTranslationAsync(_root.FullName, "example", "fr", "old");
        Assert.True(await service.EntryExists("example", "fr"));
        var previous = await File.ReadAllTextAsync(marker);
        Assert.True(await file.IsFileChanged(_root.FullName, "fr"));
        Assert.Equal(previous, await File.ReadAllTextAsync(marker));
        Assert.True(await file.IsFileChanged(_root.FullName, "fr"));

        await File.WriteAllTextAsync(output, "nouveau");
        await FileHashHelper.RecordTranslationAsync(_root.FullName, "example", "fr", "new");
        Assert.False(await file.IsFileChanged(_root.FullName, "fr"));
        File.Delete(output);
        Assert.True(await file.IsFileChanged(_root.FullName, "fr"));
    }

    [Fact]
    public async Task UnwritableDestinationMustFailTheJob()
    {
        var blocked = Path.Combine(_root.FullName, "file");
        await File.WriteAllTextAsync(blocked, "blocked");
        var service = new MarkdownBlogViewService(new MarkdownConfig { MarkdownTranslatedPath = blocked },
            NullLogger<MarkdownBlogViewService>.Instance);
        await Assert.ThrowsAnyAsync<IOException>(() => service.SavePost("example", "fr", "bonjour"));
    }

    public void Dispose() => _root.Delete(true);
}
