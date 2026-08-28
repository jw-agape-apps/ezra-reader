namespace AgapeApps.EzraReader.Publications.Helpers;

public static class PublicationIndexer
{
    public static PublicationIndex Build(Publication publication)
    {
        var index = new PublicationIndex
        {
            Publication = publication
        };

        foreach (var chapter in publication.Chapters)
        {
            index.Chapters[chapter.Number] = chapter;

            var tokens = WordTokenizer.Tokenize(
                string.Join(" ",
                    chapter.Sections
                        .SelectMany(s => s.Alineas)
                        .Select(a => a.Text)));

            index.Tokens[chapter.Number] = tokens;
        }

        return index;
    }
}