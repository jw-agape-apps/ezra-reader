namespace AgapeApps.EzraReader.Publications.Repositories;

internal interface IChapterRepository : IRepository<ChapterEntity>
{
    ChapterEntity? Get(PublicationID publicationID, BookID? bookID, int number);

    List<ChapterEntity> GetAll(PublicationID publicationID);

    List<ChapterEntity> GetAll(BookID bookID);
}