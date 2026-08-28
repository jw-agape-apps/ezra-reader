namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class FastBibleParser
{
    private static ReadOnlySpan<char> ParagraphStart => "<p id=\"p".AsSpan();
    private static ReadOnlySpan<char> ParagraphEnd => "</p>".AsSpan();
    private static ReadOnlySpan<char> StrongStart => "<strong>".AsSpan();
    private static ReadOnlySpan<char> StrongEnd => "</strong>".AsSpan();

    public static Chapter Parse(ReadOnlySpan<char> html)
    {
        var chapter = new Chapter
        {
            Sections = []
        };

        var section = new Section
        {
            Alineas = []
        };

        int pos = 0;

        while (pos < html.Length)
        {
            int paragraphIndex = html[pos..].IndexOf(ParagraphStart);

            if (paragraphIndex < 0)
                break;

            pos += paragraphIndex;

            int open = html[pos..].IndexOf('>');
            if (open < 0)
                break;

            int start = pos + open + 1;

            int close = html[start..].IndexOf(ParagraphEnd);
            if (close < 0)
                break;

            int end = start + close;

            var paragraph = html[start..end];

            var text = ParseVerse(paragraph);

            if (!string.IsNullOrWhiteSpace(text))
            {
                section.Alineas.Add(new Alinea
                {
                    Number = section.Alineas.Count + 1,
                    Text = text
                });
            }

            pos = end + ParagraphEnd.Length;
        }

        if (section.Alineas.Count == 0)
            return null;

        chapter.Sections.Add(section);

        return chapter;
    }

    private static string ParseVerse(ReadOnlySpan<char> paragraph)
    {
        int strongStart = paragraph.IndexOf(StrongStart);

        if (strongStart < 0)
            return string.Empty;

        strongStart += StrongStart.Length;

        int strongEnd = paragraph[strongStart..].IndexOf(StrongEnd);

        if (strongEnd < 0)
            return string.Empty;

        strongEnd += strongStart;

        var verseText = paragraph[(strongEnd + StrongEnd.Length)..];

        return verseText.Clean();
    }
}