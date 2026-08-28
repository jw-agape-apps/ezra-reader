namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(0)]
internal sealed class ReadHandler(
    IPublicationRepository publicationRepository,
    IBookRepository bookRepository,
    IChapterRepository chapterRepository,
    ITranslationRepository translationRepository,
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    public override bool CanHandle(Models.ImportContext context) =>
        context.ImportAction == ImportAction.Read &&
        context.IsValid &&
        context.PublicationRequest != null &&
        !IsPublicationCached(context);

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Reading publication");

            var request = context.PublicationRequest;

            Log.Information(
                "Reading publication {PublicationType}-{Language}",
                request.PublicationType,
                request.LanguageCode);

            var publication = await LoadPublication(request);

            context.PublicationResult = publication;

            HandleImportMode(context, publication);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "ReadHandler failed");

            RaiseProgress("Reading publication failed", -1);

            context.IsValid = false;
        }
    }

    private async Task HandleImportMode(
        Models.ImportContext context,
        Publication? publication)
    {
        if (context.ImportAction == ImportAction.Import)
        {
            if (publication != null)
            {
                Log.Information("Publication already imported");
                context.IsValid = false;
            }

            return;
        }

        if (publication == null)
        {
            Log.Information("Publication not found");
            context.IsValid = false;
            return;
        }

        context.Translation = await LoadTranslations(publication);
    }

    private async Task<Publication> LoadPublication(Publication request)
    {
        var entity = publicationRepository.Get(
            request.PublicationType,
            request.Issue);

        if (entity == null)
            return null;

        var publication = entity.ToDomain();

        await LoadBooks(publication);

        if (!publication.Books.Any())
            publication.Chapters = await LoadChapters(publication.ID);

        return publication;
    }

    private async Task LoadBooks(Publication publication)
    {
        var bookEntities = bookRepository.GetAll(
            publication.ID);

        foreach (var bookEntity in bookEntities)
        {
            var book = bookEntity.ToDomain();

            book.Chapters = await LoadChapters(
                publication.LanguageCode,
                book.ID);

            publication.Books.Add(book);
        }
    }

    private Task<List<Chapter>> LoadChapters(
        PublicationID publicationId)
    {
        return Task.FromResult(chapterRepository
            .GetAll(publicationId)
            .Select(e => e.ToDomain())
            .ToList());
    }

    private Task<List<Chapter>> LoadChapters(
        LanguageCode language,
        BookID bookId)
    {
        return Task.FromResult(chapterRepository
            .GetAll(bookId)
            .Select(e => e.ToDomain())
            .ToList());
    }

    private Task<Dictionary<string, string>> LoadTranslations(Publication publication)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);

        var translations = translationRepository.GetAll(
            publication.ID);

        foreach (var t in translations)
            result[t.Key] = t.Value;

        return Task.FromResult(result);
    }
}