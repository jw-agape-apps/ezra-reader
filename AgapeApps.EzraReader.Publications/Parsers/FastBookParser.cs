using AgapeApps.EzraReader.Publications.Parsers.Scanners;

namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class FastBookParser
{
    private static ReadOnlySpan<char> H2Tag => "<h2".AsSpan();
    private static ReadOnlySpan<char> PTag => "<p".AsSpan();
    private static ReadOnlySpan<char> H2Close => "</h2>".AsSpan();
    private static ReadOnlySpan<char> PClose => "</p>".AsSpan();
    private static ReadOnlySpan<char> QuestionClass => "class=\"qu\"".AsSpan();
    private static ReadOnlySpan<char> BoxSupplement => "boxSupplement".AsSpan();

    public static Chapter Parse(ReadOnlySpan<char> html)
    {
        var chapter = new Chapter
        {
            Number = 0,
            Title = ParseTitle(html),
            Sections = []
        };

        var currentSection = new Section { Alineas = [] };

        Alinea pendingQuestion = null;

        int pos = 0;

        while (pos < html.Length)
        {
            int tag = SimdTagScanner.FindTag(html[pos..], '<');

            if (tag < 0)
                break;

            pos += tag;

            if (html[pos..].StartsWith(H2Tag))
            {
                var subtitle = ExtractTag(html, ref pos, H2Close);

                chapter.Sections.Add(currentSection);

                currentSection = new Section
                {
                    SubTitle = subtitle.Clean(),
                    Alineas = []
                };

                continue;
            }

            if (html[pos..].StartsWith(PTag))
            {
                var paragraph = ExtractTag(html, ref pos, PClose);

                if (paragraph.IndexOf(BoxSupplement) >= 0)
                    continue;

                if (paragraph.IndexOf(QuestionClass) >= 0)
                {
                    pendingQuestion = new Alinea
                    {
                        Question = paragraph.Clean()
                    };

                    continue;
                }

                int number = ParseSupNumber(paragraph);

                var text = paragraph.Clean();

                if (pendingQuestion != null)
                {
                    pendingQuestion.Number = number;
                    pendingQuestion.Text = text;

                    currentSection.Alineas.Add(pendingQuestion);
                    pendingQuestion = null;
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

            pos = HtmlScanner.SkipTag(html, pos);
        }

        if (currentSection.Alineas.Count > 0)
            chapter.Sections.Add(currentSection);

        ParseStudyQuestions(html, chapter);

        if (!chapter.Sections.Any() ||
            chapter.Sections.First().Alineas.Count == 0)
            return null;

        return chapter;
    }

    private static string ParseTitle(ReadOnlySpan<char> html)
    {
        int header = html.IndexOf("<header".AsSpan());
        if (header < 0)
            return "Chapter Unknown";

        int h1 = html[header..].IndexOf("<h1".AsSpan());
        if (h1 < 0)
            return "Chapter Unknown";

        int start = html[(header + h1)..].IndexOf('>') + header + h1 + 1;

        int end = html[start..].IndexOf("</h1>".AsSpan());
        if (end < 0)
            return "Chapter Unknown";

        return html[start..(start + end)].Clean();
    }

    private static ReadOnlySpan<char> ExtractTag(
        ReadOnlySpan<char> html,
        ref int pos,
        ReadOnlySpan<char> closeTag)
    {
        int open = html[pos..].IndexOf('>') + pos + 1;

        int close = html[open..].IndexOf(closeTag);

        if (close < 0)
            return default;

        int end = open + close;

        var content = html[open..end];

        pos = end + closeTag.Length;

        return content;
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

        var number = paragraph[sup..(sup + end)];

        return int.TryParse(number.Trim(), out int n)
            ? n
            : 1;
    }

    private static void ParseStudyQuestions(
        ReadOnlySpan<char> html,
        Chapter chapter)
    {
        int pos = 0;

        while (pos < html.Length)
        {
            int li = html[pos..].IndexOf("<li>".AsSpan());

            if (li < 0)
                break;

            pos += li;

            int pStart = html[pos..].IndexOf("<p>".AsSpan());

            if (pStart < 0)
                break;

            pStart += pos + 3;

            int pEnd = html[pStart..].IndexOf("</p>".AsSpan());

            if (pEnd < 0)
                break;

            var text = html[pStart..(pStart + pEnd)].Clean();

            if (!string.IsNullOrWhiteSpace(text))
            {
                int dash = text.IndexOf('—');

                chapter.StudyQuestions.Add(
                    dash > 0
                        ? text[..dash].Trim()
                        : text);
            }

            pos = pStart + pEnd;
        }
    }
}