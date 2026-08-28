namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class ChapterListQuery(
    Publication publication,
    int? bookNumber = null)
    : IRequest<List<Chapter>>
{
    public Publication Publication { get; } = publication;
    public int? BookNumber { get; } = bookNumber;
}

internal sealed class ChapterListQueryHandler(
    IPublicationRepository publicationRepo,
    IChapterRepository chapterRepo,
    IBookRepository bookRepo,
    IMultiTenantCache cache)
    : IRequestHandler<ChapterListQuery, List<Chapter>>
{
    public async Task<List<Chapter>> Handle(
        ChapterListQuery request,
        CancellationToken cancellationToken)
    {
        var tenant = cache.GetTenant(request.Publication.LanguageCode);

        var cachedPublication = tenant.Publications.Get(request.Publication.ID);
        if (cachedPublication != null)
        {
            return GetChaptersFromCache(
                cachedPublication,
                request.BookNumber);
        }

        var publicationEntity = publicationRepo.Get(
            request.Publication.ID.Value);

        if (publicationEntity == null)
            publicationEntity = publicationRepo.Get(
                request.Publication.PublicationType,
                request.Publication.Issue);

        if (publicationEntity == null)
            return [];

        var publication = publicationEntity.ToDomain();
        publication.Chapters = LoadChaptersFromRepository(
            publication,
            request.BookNumber);

        tenant.Publications.Update(publication);

        await Task.CompletedTask;

        return publication.Chapters;
    }

    private static List<Chapter> GetChaptersFromCache(
        Publication publication,
        int? bookNumber)
    {
        if (bookNumber.HasValue)
        {
            var book = publication.Books
                .FirstOrDefault(b => b.Number == bookNumber.Value);

            if (book != null)
                return book.Chapters;
        }

        return publication.Chapters;
    }

    private List<Chapter> LoadChaptersFromRepository(
        Publication publication,
        int? bookNumber)
    {
        List<ChapterEntity> chapterEntities = [];

        if (bookNumber.HasValue)
        {
            var bookEntity = bookRepo.Get(
                publication.ID,
                bookNumber.Value);

            if (bookEntity != null)
            {
                chapterEntities = chapterRepo
                    .GetAll(new BookID(bookEntity.ID));
            }
        }

        if (!chapterEntities.Any())
        {
            chapterEntities = chapterRepo
                .GetAll(publication.ID);
        }

        return chapterEntities
            .Select(e => e.ToDomain())
            .OrderBy(c => c.Number)
            .ToList();
    }
}