namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class EpubTocParser
{
    public static List<TocEntry> Parse(string unzippedFolder)
    {
        var opfPath = GetOpfPath(unzippedFolder);

        if (opfPath == null)
            return [];

        var fullOpfPath = Path.Combine(unzippedFolder, opfPath);

        var opf = File.ReadAllText(fullOpfPath).AsSpan();

        var manifest = ParseManifest(opf);

        var spine = ParseSpine(opf, manifest);

        var titles = ParseNav(unzippedFolder);

        var toc = new List<TocEntry>(spine.Count);

        int order = 0;

        foreach (var href in spine)
        {
            titles.TryGetValue(href, out var title);

            toc.Add(new TocEntry
            {
                Href = href,
                Title = title ?? Path.GetFileNameWithoutExtension(href),
                Order = order++
            });
        }

        return toc;
    }

    private static string GetOpfPath(string root)
    {
        var container = Directory
            .GetFiles(root, "container.xml", SearchOption.AllDirectories)
            .FirstOrDefault();

        if (container == null)
            return null;

        var span = File.ReadAllText(container).AsSpan();

        int start = span.IndexOf("full-path=\"".AsSpan());

        if (start < 0)
            return null;

        start += 11;

        int end = span[start..].IndexOf('"');

        return span.Slice(start, end).ToString();
    }

    private static Dictionary<string, string> ParseManifest(ReadOnlySpan<char> html)
    {
        Dictionary<string, string> manifest = new();

        int pos = 0;

        while (pos < html.Length)
        {
            int item = html[pos..].IndexOf("<item".AsSpan());

            if (item < 0)
                break;

            pos += item;

            var id = ExtractAttribute(html, pos, "id");
            var href = ExtractAttribute(html, pos, "href");

            if (id != null && href != null)
                manifest[id] = href;

            pos++;
        }

        return manifest;
    }

    private static List<string> ParseSpine(
        ReadOnlySpan<char> html,
        Dictionary<string, string> manifest)
    {
        List<string> order = [];

        int pos = 0;

        while (pos < html.Length)
        {
            int item = html[pos..].IndexOf("<itemref".AsSpan());

            if (item < 0)
                break;

            pos += item;

            var idref = ExtractAttribute(html, pos, "idref");

            if (idref != null && manifest.TryGetValue(idref, out var href))
                order.Add(href);

            pos++;
        }

        return order;
    }

    private static Dictionary<string, string> ParseNav(string root)
    {
        var nav = Directory
            .GetFiles(root, "nav.xhtml", SearchOption.AllDirectories)
            .FirstOrDefault();

        if (nav == null)
            return new();

        var span = File.ReadAllText(nav).AsSpan();

        Dictionary<string, string> titles = new();

        int pos = 0;

        while (pos < span.Length)
        {
            int href = span[pos..].IndexOf("href=\"".AsSpan());

            if (href < 0)
                break;

            pos += href + 6;

            int endHref = span[pos..].IndexOf('"');

            var link = span.Slice(pos, endHref).ToString();

            int textStart = span[(pos + endHref)..].IndexOf('>');

            if (textStart < 0)
                break;

            textStart += pos + endHref + 1;

            int textEnd = span[textStart..].IndexOf('<');

            if (textEnd < 0)
                break;

            var title = span.Slice(textStart, textEnd).ToString().Trim();

            titles[link] = title;

            pos = textStart + textEnd;
        }

        return titles;
    }


    private static string ExtractAttribute(
        ReadOnlySpan<char> span,
        int pos,
        string attribute)
    {
        var search = $"{attribute}=\"".AsSpan();

        int start = span[pos..].IndexOf(search);

        if (start < 0)
            return null;

        start += pos + search.Length;

        int end = span[start..].IndexOf('"');

        return span.Slice(start, end).ToString();
    }
}