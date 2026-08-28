namespace AgapeApps.EzraReader.Publications.Helpers;

public static class ReaderIndexBuilder
{
    public static PublicationIndex Build(Publication publication)
    {
        var index = new PublicationIndex
        {
            Publication = publication
        };

        foreach (var chapter in publication.Chapters)
        {
            var tokens = WordTokenizer.Tokenize(
                string.Join(" ",
                    chapter.Sections
                        .SelectMany(s => s.Alineas)
                        .Select(a => a.Text)));

            var tokenIndex = tokens
                .Select(t => new TokenIndex
                {
                    Word = t.Word,
                    OrpIndex = t.OrpIndex,
                    PauseMs = PauseCalculator.Calculate(t, 550)
                })
                .ToArray();

            // index.Chapters[chapter.Number] = new ChapterIndex
            // {
            //     ChapterNumber = chapter.Number,
            //     Tokens = tokenIndex
            // };
        }

        return index;
    }
}