namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class ParserResolver
{
    public static Chapter Parse(
        PublicationType type,
        YearMonth issue,
        ReadOnlySpan<char> html)
    {
        return type switch
        {
            PublicationType.NewWorldTranslation =>
                FastBibleParser.Parse(html),

            PublicationType.WatchtowerStudy =>
                issue != null && issue.year < 2020
                    ? FastWatchtowerStudyOldParser.Parse(html)
                    : FastWatchtowerStudyParser.Parse(html),

            _ =>
                FastBookParser.Parse(html)
        };
    }
}