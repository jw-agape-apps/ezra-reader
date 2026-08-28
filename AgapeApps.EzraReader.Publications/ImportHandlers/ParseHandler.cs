namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(5)]
internal sealed class ParseHandler(
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    public override bool CanHandle(Models.ImportContext context) =>
        context.IsValid &&
        (context.HtmlDocuments.Count > 0 || context.Books.Count > 0);

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Parsing publication");

            if (context.Books.Count > 0)
                ParseBooks(context);
            else
                ParseDocuments(context);

            var tenant = Cache.GetTenant(context.PublicationRequest.LanguageCode);
            tenant.Publications.Update(
                context.PublicationRequest);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Parsing failed");
            context.IsValid = false;
        }
    }

    private static void ParseDocuments(Models.ImportContext context)
    {
        var chapters = ParseChapters(
            context.HtmlDocuments,
            context.PublicationType,
            context.PublicationRequest.Issue,
            context.PublicationRequest.ID);

        if (chapters.Count == 0)
            return;

        if (context.ImportAction == ImportAction.Read)
            context.PublicationResult.Chapters = chapters;
        else
            context.PublicationRequest.Chapters = chapters;
    }

    private static void ParseBooks(Models.ImportContext context)
    {
        int bookNumber = 1;

        foreach (var (bookTitle, documents) in context.Books)
        {
            var chapters = ParseChapters(
                documents,
                context.PublicationType,
                context.PublicationRequest.Issue,
                context.PublicationRequest.ID);

            if (chapters.Count == 0)
                continue;

            var book = new Book
            {
                PublicationID = context.PublicationRequest.ID,
                Number = bookNumber++,
                Title = bookTitle,
                Chapters = chapters
            };

            AddBookToPublication(context, book);
        }
    }

    private static List<Chapter> ParseChapters(
        Dictionary<string, string> documents,
        PublicationType publicationType,
        YearMonth issue,
        PublicationID publicationID)
    {
        int count = documents.Count;

        if (count == 0)
            return [];

        var result = new Chapter[count];
        int index = -1;

        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = Environment.ProcessorCount
        };

        var partitioner = Partitioner.Create(documents);

        Parallel.ForEach(partitioner, options, doc =>
        {
            var (documentName, html) = doc;

            try
            {
                ReadOnlySpan<char> span = html.AsSpan();

                var chapter = ParserResolver.Parse(
                    publicationType,
                    issue,
                    span);

                if (chapter == null || chapter.Sections.Count == 0)
                    return;

                chapter.PublicationID = publicationID;
                chapter.DocumentName = documentName;

                int pos = Interlocked.Increment(ref index);
                result[pos] = chapter;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Parsing failed for {Document}", documentName);
            }
        });

        int length = index + 1;

        if (length <= 0)
            return [];

        Array.Resize(ref result, length);

        var ordered = result
            .OrderBy(c => c.Number)
            .ToList();

        NormalizeChapterNumbers(ordered);

        return ordered;
    }
    private static void NormalizeChapterNumbers(List<Chapter> chapters)
    {
        if (chapters.Count == 0)
            return;

        if (chapters[0].Number != 0)
            return;

        int number = 1;

        foreach (var chapter in chapters)
        {
            if (chapter.Number == 0)
                chapter.Number = number++;
            else
                number = chapter.Number + 1;
        }
    }

    private static void AddBookToPublication(
        Models.ImportContext context,
        Book book)
    {
        if (context.ImportAction == ImportAction.Read)
            context.PublicationResult.Books.Add(book);
        else
            context.PublicationRequest.Books.Add(book);
    }
}