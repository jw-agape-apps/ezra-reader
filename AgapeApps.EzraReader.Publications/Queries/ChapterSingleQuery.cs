namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class ChapterSingleQuery(ChapterID chapterID)
    : IRequest<Chapter>
{
    public ChapterID ChapterID { get; } = chapterID;
}

internal sealed class ChapterSingleQueryHandler(
    IChapterRepository chapterRepository,
    IPublicationRepository publicationRepository,
    IMultiTenantCache cache)
    : IRequestHandler<ChapterSingleQuery, Chapter?>
{
    public async Task<Chapter?> Handle(
        ChapterSingleQuery request,
        CancellationToken cancellationToken)
    {
        var chapter = FindChapterInCache(request.ChapterID);
        if (chapter != null)
            return chapter;

        var entity = chapterRepository.Get(request.ChapterID.Value);
        if (entity == null)
            return null;

        var domainChapter = entity.ToDomain();

        return domainChapter;
    }

    private Chapter FindChapterInCache(ChapterID chapterID)
    {
        foreach (LanguageCode language in Enum.GetValues<LanguageCode>())
        {
            var tenant = cache.GetTenant(language);

            foreach (var publication in tenant.Publications.GetAll())
            {
                var chapter = publication.Chapters
                    .FirstOrDefault(c => c.ID == chapterID);

                if (chapter != null)
                    return chapter;

                foreach (var book in publication.Books)
                {
                    chapter = book.Chapters
                        .FirstOrDefault(c => c.ID == chapterID);

                    if (chapter != null)
                        return chapter;
                }
            }
        }

        return null;
    }
}