using System.IO.Hashing;
using Mostlylucid.Shared.Helpers;

namespace Mostlylucid.MarkdownTranslator;

public static class FileHashHelper
{
    // A marker is a receipt for a completed write. Looking for work must never produce one.
    public static async Task<bool> IsFileChanged(this string filePath, string outDir, string language)
    {
        var stem = Path.Combine(outDir, $"{Path.GetFileNameWithoutExtension(filePath)}.{language}");
        var receipt = stem + ".hash";
        var output = new FileInfo(stem + ".md");
        if (!output.Exists || output.Length == 0 || !File.Exists(receipt)) return true;

        var saved = await File.ReadAllTextAsync(receipt);
        if (saved.StartsWith("v2:", StringComparison.Ordinal))
            return saved != "v2:" + (await File.ReadAllTextAsync(filePath)).ContentHash();

        // Older workers wrote the marker before calling NMT. A newer marker than
        // the output can mean the last attempt failed and left a stale translation.
        if (File.GetLastWriteTimeUtc(receipt) > output.LastWriteTimeUtc) return true;
        var expected = Convert.ToBase64String(XxHash64.Hash(await File.ReadAllBytesAsync(filePath)));
        foreach (var ch in Path.GetInvalidFileNameChars()) expected = expected.Replace(ch, '_');
        return saved != expected;
    }

    public static Task RecordTranslationAsync(string directory, string slug, string language, string source) =>
        File.WriteAllTextAsync(Path.Combine(directory, $"{slug}.{language}.hash"), "v2:" + source.ContentHash());
}
