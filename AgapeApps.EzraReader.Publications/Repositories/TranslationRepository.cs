namespace AgapeApps.EzraReader.Publications.Repositories;

internal sealed class TranslationRepository
    : BaseRepository<TranslationEntity>,
      ITranslationRepository
{
    public TranslationRepository(
        IDatabaseFactory databaseFactory,
        ILanguageContext languageContext)
        : base(databaseFactory, languageContext)
    { }

    public TranslationEntity Get(
        PublicationID publicationID,
        string key)
    {
        return Get(t =>
            t.PublicationID == publicationID.Value &&
            t.Key == key);
    }

    public List<TranslationEntity> GetAll(
        PublicationID publicationID)
    {
        return GetAll(t =>
            t.PublicationID == publicationID.Value);
    }
}