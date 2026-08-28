namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class ParserDetector
{
    public static PublicationParserType Detect(ReadOnlySpan<char> html)
    {
        if (html.IndexOf("data-pnum".AsSpan()) >= 0)
            return PublicationParserType.WatchtowerStudy;

        if (html.IndexOf("class=\"parNum\"".AsSpan()) >= 0)
            return PublicationParserType.WatchtowerStudy;

        if (html.IndexOf("<strong>".AsSpan()) >= 0 &&
            html.IndexOf("id=\"p".AsSpan()) >= 0)
            return PublicationParserType.Bible;

        return PublicationParserType.Book;
    }
}