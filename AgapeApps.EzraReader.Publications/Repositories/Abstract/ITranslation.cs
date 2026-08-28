namespace AgapeApps.EzraReader.Publications.Repositories;

internal interface ITranslationRepository : IRepository<TranslationEntity>
{
    TranslationEntity Get(PublicationID publicationID, string key);

    List<TranslationEntity> GetAll(PublicationID publicationID);
}