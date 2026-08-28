namespace AgapeApps.EzraReader.Publications.Repositories;

internal sealed class ChapterRepository
    : BaseRepository<ChapterEntity>,
      IChapterRepository
{
    public ChapterRepository(
        IDatabaseFactory databaseFactory,
        ILanguageContext languageContext)
        : base(databaseFactory, languageContext)
    { }

    public ChapterEntity? Get(
        PublicationID publicationID,
        BookID? bookID,
        int number)
    {
        Guid? guidBookID = bookID?.Value;

        return Get(c =>
            c.PublicationID == publicationID.Value &&
            c.BookID == guidBookID &&
            c.Number == number);
    }

    public List<ChapterEntity> GetAll(PublicationID publicationID)
        => GetAll(c =>
            c.PublicationID == publicationID.Value);

    public List<ChapterEntity> GetAll(BookID bookID)
        => GetAll(c =>
            c.BookID == bookID.Value);
}