namespace AgapeApps.EzraReader.Publications.Parsers;

internal enum WatchtowerState
{
    Text,
    Tag,
    Paragraph,
    Section
}
internal static class UltraFastWatchtowerParser
{
    public static Chapter Parse(ReadOnlySpan<char> html)
    {
        var chapter = new Chapter
        {
            Sections = []
        };

        Section currentSection = new() { Alineas = [] };
        Alinea currentAlinea = null;

        WatchtowerState state = WatchtowerState.Text;

        int textStart = 0;

        for (int i = 0; i < html.Length; i++)
        {
            char c = html[i];

            if (c != '<') continue;

            var tag = ReadTag(html, i, out int tagEnd);

            if (tag.SequenceEqual("h2".AsSpan()))
            {
                var subtitle = ReadText(html, tagEnd, "</h2>");

                if (currentSection.Alineas.Count > 0)
                    chapter.Sections.Add(currentSection);

                currentSection = new Section
                {
                    SubTitle = subtitle.Clean(),
                    Alineas = []
                };
            }

            else if (tag.SequenceEqual("p".AsSpan()))
            {
                var paragraph = ReadText(html, tagEnd, "</p>");

                if (paragraph.IndexOf("class=\"qu\"".AsSpan()) >= 0)
                {
                    currentAlinea = new Alinea
                    {
                        Question = paragraph.Clean()
                    };
                }
                else
                {
                    int number = ParseSupNumber(paragraph);

                    var text = paragraph.Clean();

                    if (currentAlinea != null)
                    {
                        currentAlinea.Number = number;
                        currentAlinea.Text = text;

                        currentSection.Alineas.Add(currentAlinea);
                        currentAlinea = null;
                    }
                    else
                    {
                        currentSection.Alineas.Add(new Alinea
                        {
                            Number = number,
                            Text = text
                        });
                    }
                }
            }

            i = tagEnd;
        }

        if (currentSection.Alineas.Count > 0)
            chapter.Sections.Add(currentSection);

        return chapter;
    }

    private static ReadOnlySpan<char> ReadTag(
        ReadOnlySpan<char> html,
        int start,
        out int tagEnd)
    {
        int tagStart = start + 1;

        int i = tagStart;

        while (i < html.Length &&
               html[i] != '>' &&
               html[i] != ' ')
            i++;

        tagEnd = html[start..].IndexOf('>') + start;

        return html[tagStart..i];
    }

    private static ReadOnlySpan<char> ReadText(
        ReadOnlySpan<char> html,
        int start,
        string endTag)
    {
        int open = start + 1;

        int close = html[open..].IndexOf(endTag);

        if (close < 0)
            return default;

        return html.Slice(open, close);
    }

    private static int ParseSupNumber(ReadOnlySpan<char> span)
    {
        int sup = span.IndexOf("<sup>".AsSpan());

        if (sup < 0)
            return 1;

        sup += 5;

        int end = span[sup..].IndexOf("</sup>".AsSpan());

        if (end < 0)
            return 1;

        return int.TryParse(span.Slice(sup, end), out int n)
            ? n
            : 1;
    }
}
