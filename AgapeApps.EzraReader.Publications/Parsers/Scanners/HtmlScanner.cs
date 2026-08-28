namespace AgapeApps.EzraReader.Publications.Parsers.Scanners;

internal static class HtmlScanner
{
    public static int SkipTag(ReadOnlySpan<char> html, int position)
    {
        int end = html.Slice(position).IndexOf('>');

        if (end < 0)
            return html.Length;

        return position + end + 1;
    }

    public static bool IsTag(ReadOnlySpan<char> span, int index)
        => span[index] == '<';
}