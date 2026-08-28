namespace AgapeApps.EzraReader.Publications.Repositories;

internal sealed class BookRepository
    : BaseRepository<BookEntity>,
      IBookRepository
{
    public BookRepository(
        IDatabaseFactory databaseFactory,
        ILanguageContext languageContext)
        : base(databaseFactory, languageContext)
    { }

    public BookEntity Get(PublicationID publicationID, int number)
        => Get(b =>
            b.PublicationID == publicationID.Value &&
            b.Number == number);

    public List<BookEntity> GetAll(PublicationID publicationID)
        => GetAll(b =>
            b.PublicationID == publicationID.Value);
}