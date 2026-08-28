using AgapeApps.EzraReader.Publications.Parsers.Scanners;

namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class FastWatchtowerStudyParser
{
    private static ReadOnlySpan<char> H2Start => "<h2".AsSpan();
    private static ReadOnlySpan<char> ParagraphStart => "<p".AsSpan();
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
            int tagIndex = SimdTagScanner.FindTag(html[pos..], '<');

            if (tagIndex < 0)
                break;

            pos += tagIndex;

            if (html[pos..].StartsWith(H2Start))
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

            if (html[pos..].StartsWith(ParagraphStart))
            {
                var paragraph = ExtractTagText(html, ref pos, "p");

                if (paragraph.IndexOf("boxSupplement".AsSpan()) >= 0)
                    continue;

                if (paragraph.IndexOf("class=\"qu\"".AsSpan()) >= 0)
                {
                    int number2 = ParseStrongNumber(paragraph);

                    var clean = paragraph.Clean();

                    currentAlinea = new Alinea
                    {
                        Number = number2,
                        Question = clean
                    };

                    continue;
                }

                if (TryParseParagraphNumber(paragraph, out int number))
                {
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

                if (paragraph.StartsWith("id=\"p1\"".AsSpan()))
                {
                    chapter.Number = ParseChapterNumber(paragraph);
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
        int h1Index = html.IndexOf("<h1".AsSpan());

        if (h1Index < 0)
            return "Chapter Unknown";

        int start = html[h1Index..].IndexOf('>') + h1Index + 1;

        int end = html[start..].IndexOf("</h1>".AsSpan());

        if (end < 0)
            return "Chapter Unknown";

        var title = html.Slice(start, end);

        Span<char> buffer = stackalloc char[title.Length];

        int len = title.RemoveTags(buffer);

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

                var number = paragraph[start..i];

                if (int.TryParse(number, out int result))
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

    private static bool TryParseParagraphNumber(ReadOnlySpan<char> paragraph, out int number)
    {
        number = 0;

        int spanIndex = paragraph.IndexOf("class=\"parNum\"".AsSpan());

        if (spanIndex < 0)
            return false;

        int attrIndex = paragraph.IndexOf("data-pnum=\"".AsSpan());

        if (attrIndex < 0)
            return false;

        attrIndex += 11;

        int end = paragraph[attrIndex..].IndexOf('"');

        if (end < 0)
            return false;

        var numSpan = paragraph.Slice(attrIndex, end);

        return int.TryParse(numSpan, out number);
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