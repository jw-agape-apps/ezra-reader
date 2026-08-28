namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class FastWatchtowerStudyOldParser
{
    private static ReadOnlySpan<char> H2Tag => "<h2".AsSpan();
    private static ReadOnlySpan<char> ParagraphTag => "<p".AsSpan();
    private static ReadOnlySpan<char> ParagraphEnd => "</p>".AsSpan();

    public static Chapter Parse(ReadOnlySpan<char> html)
    {
        var chapter = new Chapter
        {
            Number = 0,
            Title = ParseTitle(html),
            Sections = []
        };

        var currentSection = new Section { Alineas = [] };
        Alinea currentAlinea = null;

        int pos = 0;

        while (pos < html.Length)
        {
            int tagIndex = HtmlVectorScanner.FindTag(html[pos..], '<');

            if (tagIndex < 0)
                break;

            pos += tagIndex;

            if (html[pos..].StartsWith(H2Tag))
            {
                var subtitle = ExtractTagText(html, ref pos, "h2");

                if (currentSection.Alineas.Count > 0)
                    chapter.Sections.Add(currentSection);

                currentSection = new Section
                {
                    SubTitle = subtitle.Trim(),
                    Alineas = []
                };

                continue;
            }

            if (html[pos..].StartsWith(ParagraphTag))
            {
                var paragraph = ExtractTagText(html, ref pos, "p");

                if (paragraph.IndexOf("boxSupplement".AsSpan()) >= 0)
                    continue;

                int number = 0;

                if (paragraph.IndexOf("id=\"p1\"".AsSpan()) >= 0)
                {
                    chapter.Number = ParseChapterNumber(paragraph);
                    continue;
                }

                if (paragraph.IndexOf("class=\"qu\"".AsSpan()) >= 0)
                {
                    number = ParseStrongNumber(paragraph);

                    var question = paragraph.Clean();

                    currentAlinea = new Alinea
                    {
                        Number = number,
                        Question = question
                    };

                    continue;
                }

                number = ParseSupNumber(paragraph);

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

                continue;
            }

            pos++;
        }

        if (currentSection.Alineas.Count > 0)
            chapter.Sections.Add(currentSection);

        ParseStudyQuestions(html, chapter);

        if (!chapter.Sections.Any() || chapter.Sections.First().Alineas.Count == 0)
            return null;

        return chapter;
    }

    private static string ParseTitle(ReadOnlySpan<char> html)
    {
        int headerIndex = html.IndexOf("<header".AsSpan());

        if (headerIndex < 0)
            return "Chapter Unknown";

        int h1Index = html[headerIndex..].IndexOf("<h1".AsSpan());

        if (h1Index < 0)
            return "Chapter Unknown";

        int start = html[(headerIndex + h1Index)..].IndexOf('>') + headerIndex + h1Index + 1;

        int end = html[start..].IndexOf("</h1>".AsSpan());

        if (end < 0)
            return "Chapter Unknown";

        var span = html.Slice(start, end);

        Span<char> buffer = stackalloc char[span.Length];

        int len = span.RemoveTags(buffer);

        return new string(buffer[..len]).Trim();
    }

    private static string ExtractTagText(ReadOnlySpan<char> html, ref int pos, string tag)
    {
        int open = html[pos..].IndexOf('>') + pos + 1;

        int close = html[open..].IndexOf($"</{tag}>".AsSpan());

        if (close < 0)
            return "";

        int end = open + close;

        var text = html.Slice(open, end - open).ToString();

        pos = end + tag.Length + 3;

        return text;
    }

    private static int ParseChapterNumber(ReadOnlySpan<char> paragraph)
    {
        for (int i = 0; i < paragraph.Length; i++)
        {
            if (char.IsDigit(paragraph[i]))
            {
                int start = i;

                while (i < paragraph.Length && char.IsDigit(paragraph[i]))
                    i++;

                var num = paragraph[start..i];

                if (int.TryParse(num, out int result))
                    return result;

                break;
            }
        }

        return 0;
    }

    private static int ParseStrongNumber(ReadOnlySpan<char> paragraph)
    {
        int strong = paragraph.IndexOf("<strong>".AsSpan());

        if (strong < 0)
            return 0;

        strong += 8;

        int end = paragraph[strong..].IndexOf("</strong>".AsSpan());

        if (end < 0)
            return 0;

        var number = paragraph.Slice(strong, end);

        int result = 0;

        foreach (var c in number)
        {
            if (char.IsDigit(c))
                result = result * 10 + (c - '0');
        }

        return result;
    }

    private static int ParseSupNumber(ReadOnlySpan<char> paragraph)
    {
        int sup = paragraph.IndexOf("<sup>".AsSpan());

        if (sup < 0)
            return 1;

        sup += 5;

        int end = paragraph[sup..].IndexOf("</sup>".AsSpan());

        if (end < 0)
            return 1;

        var span = paragraph.Slice(sup, end);

        return int.TryParse(span, out int result) ? result : 1;
    }

    private static void ParseStudyQuestions(ReadOnlySpan<char> html, Chapter chapter)
    {
        int pos = 0;

        while (true)
        {
            int li = html[pos..].IndexOf("<li>".AsSpan());

            if (li < 0)
                break;

            pos += li;

            int open = html[pos..].IndexOf("<p>".AsSpan());

            if (open < 0)
                break;

            open += pos + 3;

            int close = html[open..].IndexOf("</p>".AsSpan());

            if (close < 0)
                break;

            var span = html.Slice(open, close);

            Span<char> buffer = stackalloc char[span.Length];

            int len = span.RemoveTags(buffer);

            var text = buffer[..len].NormalizeWhitespace();

            if (!string.IsNullOrWhiteSpace(text))
                chapter.StudyQuestions.Add(text);

            pos = open + close;
        }
    }
}