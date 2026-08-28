namespace AgapeApps.EzraReader.Publications.Parsers.Scanners;

internal static class HtmlVectorScanner
{
    public static int FindTag(ReadOnlySpan<char> html, char first)
    {
        int length = html.Length;

        for (int i = 0; i < length; i++)
        {
            if (html[i] == first)
                return i;
        }

        return -1;
    }
}