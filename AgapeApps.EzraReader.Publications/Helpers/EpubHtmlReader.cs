namespace AgapeApps.EzraReader.Publications.Helpers;

using System.IO.Compression;

internal static class EpubHtmlReader
{
    public static IEnumerable<(string Name, string Html)> ReadHtml(string epubPath)
    {
        using var archive = ZipFile.OpenRead(epubPath);

        foreach (var entry in archive.Entries)
        {
            if (!entry.FullName.EndsWith(".xhtml", StringComparison.OrdinalIgnoreCase) &&
                !entry.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
                continue;

            using var stream = entry.Open();
            using var reader = new StreamReader(stream);

            var html = reader.ReadToEnd();

            var name = Path.GetFileNameWithoutExtension(entry.Name);

            yield return (name, html);
        }
    }
}