namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(4)]
internal sealed class TableOfContentsHandler(
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    public override bool CanHandle(Models.ImportContext context) =>
        context.IsValid &&
        !string.IsNullOrWhiteSpace(context.UnzippedFolder) &&
        Directory.Exists(context.UnzippedFolder);

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Reading table of contents");

            Log.Information(
                "Reading EPUB TOC from {Folder}",
                context.UnzippedFolder);

            var toc = EpubTocParser.Parse(context.UnzippedFolder);

            if (toc.Count == 0)
            {
                Log.Warning("No TOC entries found");
                return;
            }

            context.Toc = toc;

            context.HtmlDocuments = LoadHtmlDocuments(
                context.UnzippedFolder,
                toc);

            Log.Information(
                "Loaded {Count} HTML documents",
                context.HtmlDocuments.Count);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "TableOfContentsHandler failed");

            RaiseProgress("Reading TOC failed", -1);

            context.IsValid = false;
        }
    }

    private static Dictionary<string, string> LoadHtmlDocuments(
        string root,
        List<TocEntry> toc)
    {
        var documents = new Dictionary<string, string>(
            toc.Count,
            StringComparer.Ordinal);

        foreach (var entry in toc)
        {
            var path = ResolvePath(root, entry.Href);

            if (path == null)
            {
                Log.Warning(
                    "Chapter file not found: {Href}",
                    entry.Href);
                continue;
            }

            documents[entry.Href] = File.ReadAllText(path);
        }

        return documents;
    }

    private static string? ResolvePath(string root, string relativePath)
    {
        var candidate = Path.Combine(root, relativePath);

        if (File.Exists(candidate))
            return candidate;

        // fallback if EPUB structure is nested
        var fileName = Path.GetFileName(relativePath);

        return Directory
            .EnumerateFiles(root, fileName, SearchOption.AllDirectories)
            .FirstOrDefault();
    }
}