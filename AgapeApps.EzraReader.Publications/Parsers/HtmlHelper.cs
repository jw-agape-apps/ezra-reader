namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class HtmlHelper
{
    public static int RemoveTags(
        this ReadOnlySpan<char> input,
        Span<char> output)
    {
        bool inside = false;
        int index = 0;

        foreach (var c in input)
        {
            inside |= c == '<';
            inside &= c != '>';

            if (!inside && c != '>')
                output[index++] = c;
        }

        return index;
    }

    public static string RemoveBrackets(this ReadOnlySpan<char> input)
    {
        Span<char> buffer = stackalloc char[input.Length];

        int index = 0;
        bool inside = false;

        foreach (var c in input)
        {
            if (c == '(')
            {
                inside = true;
                continue;
            }

            if (c == ')')
            {
                inside = false;
                continue;
            }

            if (!inside)
                buffer[index++] = c;
        }

        return new string(buffer[..index]).Trim();
    }

    public static string NormalizeWhitespace(this ReadOnlySpan<char> input)
    {
        Span<char> buffer = stackalloc char[input.Length];

        int index = 0;
        bool lastWasSpace = false;

        foreach (var c in input)
        {
            bool isSpace = char.IsWhiteSpace(c);

            if (isSpace)
            {
                if (lastWasSpace)
                    continue;

                buffer[index++] = ' ';
                lastWasSpace = true;
            }
            else
            {
                buffer[index++] = c;
                lastWasSpace = false;
            }
        }

        return new string(buffer[..index]);
    }

    public static string Clean(this ReadOnlySpan<char> input)
    {
        Span<char> buffer = stackalloc char[input.Length];

        int index = 0;

        bool insideTag = false;
        bool insideBracket = false;
        bool lastWasSpace = false;

        foreach (var c in input)
        {
            if (c == '<')
            {
                insideTag = true;
                continue;
            }

            if (c == '>')
            {
                insideTag = false;
                continue;
            }

            if (insideTag)
                continue;

            if (c == '(')
            {
                insideBracket = true;
                continue;
            }

            if (c == ')')
            {
                insideBracket = false;
                continue;
            }

            if (insideBracket)
                continue;

            if (char.IsWhiteSpace(c))
            {
                if (lastWasSpace)
                    continue;

                buffer[index++] = ' ';
                lastWasSpace = true;
                continue;
            }

            lastWasSpace = false;

            buffer[index++] = c;
        }

        return new string(buffer[..index]).Trim();
    }
}