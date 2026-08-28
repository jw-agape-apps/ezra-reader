namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(6)]
internal sealed class StoreHandler(
    IPublicationRepository publicationRepository,
    IBookRepository bookRepository,
    IChapterRepository chapterRepository,
    ITranslationRepository translationRepository,
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    private bool _publicationExist;

    public override bool CanHandle(Models.ImportContext context)
    {
        return context.IsValid &&
               (context.PublicationRequest.Chapters.Any() ||
                context.PublicationRequest.Books.Any());
    }

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Storing publication");

            var publication = context.PublicationRequest;

            Log.Information(
                "Storing publication {PublicationType}-{Language}",
                publication.PublicationType,
                Settings.LanguageCode);

            var publicationId = await UpsertPublicationAsync(publication);

            if (! _publicationExist)
            {
                if (publication.Books.Count > 0)
                    await StoreBooksAsync(publication, publicationId);
                else
                    await StoreChaptersAsync(publicationId, publication.Chapters);

                if (context.Translation.Count > 0)
                    await StoreTranslationsAsync(publicationId, context.Translation);
            }

            RaiseProgress("Publication stored");

            Log.Information("Publication stored successfully");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "StoreHandler failed");

            RaiseProgress("Storing publication failed", -1);

            context.IsValid = false;
        }
    }

    private Task<PublicationID> UpsertPublicationAsync(Publication publication)
    {
        var existing = publicationRepository.Get(
            publication.PublicationType,
            publication.Issue);

        _publicationExist = existing != null;

        if (existing == null)
        {
            Log.Information("Insert publication {Publication}", publication);

            publicationRepository.Insert(publication.ToEntity());

            return Task.FromResult(publication.ID);
        }

        Log.Information("Update publication {Publication}", publication);

        var id = new PublicationID(existing.ID);

        publication.ID = id;

        publicationRepository.Update(publication.ToEntity());

        return Task.FromResult(id);
    }

    private async Task StoreBooksAsync(
        Publication publication,
        PublicationID publicationId)
    {
        foreach (var book in publication.Books)
        {
            book.PublicationID = publicationId;

            Log.Information("Storing book {Book}", book.Title);

            var existing = bookRepository.Get(
                publicationId,
                book.Number);

            if (existing == null)
            {
                bookRepository.Insert(book.ToEntity());
            }
            else
            {
                book.ID = new BookID(existing.ID);

                bookRepository.Update(book.ToEntity());
            }

            if (book.Chapters.Count > 0)
            {
                await StoreChaptersAsync(
                    publicationId,
                    book.Chapters,
                    book.ID);
            }
        }
    }

    private async Task StoreChaptersAsync(
        PublicationID publicationId,
        List<Chapter> chapters,
        BookID? bookId = null)
    {
        foreach (var chapter in chapters)
        {
            chapter.PublicationID = publicationId;
            chapter.BookID = bookId;

            var existing = chapterRepository.Get(
                publicationId,
                bookId,
                chapter.Number);

            if (existing == null)
            {
                Log.Information("Insert chapter {Chapter}", chapter.Title);

                chapterRepository.Insert(chapter.ToEntity());
            }
            else
            {
                Log.Information("Update chapter {Chapter}", chapter.Title);

                chapter.ID = new ChapterID(existing.ID);

                chapterRepository.Update(chapter.ToEntity());
            }
        }

        await Task.CompletedTask;
    }

    private async Task StoreTranslationsAsync(
        PublicationID publicationId,
        Dictionary<string, string> translations)
    {
        foreach (var (key, value) in translations)
        {
            var existing = translationRepository.Get(publicationId, key);

            if (existing == null)
            {
                Log.Information("Insert translation {Key}", key);

                var translation = new Translation
                {
                    PublicationID = publicationId,
                    Key = key,
                    Value = value
                };

                translationRepository.Insert(translation.ToEntity());
            }
            else
            {
                Log.Information("Update translation {Key}", key);

                existing.Value = value;

                translationRepository.Update(existing);
            }
        }

        await Task.CompletedTask;
    }
}