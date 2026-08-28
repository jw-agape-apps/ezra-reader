namespace AgapeApps.EzraReader.Publications.Parsers.Tokenizers;

public static class WordTokenizer
{
    public static List<WordToken> Tokenize(string text)
    {
        int estimated = text.Length / 5;

        var tokens = new List<WordToken>(estimated);

        var span = text.AsSpan();

        int start = 0;

        for (int i = 0; i < span.Length; i++)
        {
            if (IsSeparator(span[i]))
            {
                AddToken(span.Slice(start, i - start), tokens);
                start = i + 1;
            }
        }

        if (start < span.Length)
            AddToken(span.Slice(start), tokens);

        return tokens;
    }

    private static bool IsSeparator(char c) => c switch
    {
        ' ' or '\n' or '\r' or '\t' => true,
        _ => false
    };

    private static bool IsPunctuation(char c) => c switch
    {
        '.' or ',' or ';' or ':' or '?' or '!' => true,
        _ => false
    };

    private static void AddToken(ReadOnlySpan<char> span, List<WordToken> tokens)
    {
        if (span.Length == 0)
            return;

        char last = span[^1];

        if (IsPunctuation(last))
        {
            tokens.Add(new WordToken(span[..^1].ToString(), last));
        }
        else
        {
            tokens.Add(new WordToken(span.ToString(), '\0'));
        }
    }
}