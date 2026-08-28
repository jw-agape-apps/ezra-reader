namespace AgapeApps.EzraReader.Publications.Repositories;

internal interface IBookRepository : IRepository<BookEntity>
{
    BookEntity Get(PublicationID publicationID, int number);
    List<BookEntity> GetAll(PublicationID publicationID);
}