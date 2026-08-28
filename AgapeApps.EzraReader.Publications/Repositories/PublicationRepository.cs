namespace AgapeApps.EzraReader.Publications.Repositories;

internal sealed class PublicationRepository
    : BaseRepository<PublicationEntity>,
      IPublicationRepository
{
    public PublicationRepository(
        IDatabaseFactory databaseFactory,
        ILanguageContext languageContext)
        : base(databaseFactory, languageContext)
    { }

    public List<PublicationEntity> GetAll(PublicationType publicationType)
    {
        int typeId = (int)publicationType;

        return GetAll(p =>
            p.PublicationTypeID == typeId);
    }

    public PublicationEntity Get(
        PublicationType publicationType,
        YearMonth issue)
    {
        int typeId = (int)publicationType;

        int? issueYear = issue?.year;
        int? issueMonth = issue?.month;

        return Get(p =>
            p.PublicationTypeID == typeId &&
            p.IssueYear == issueYear &&
            p.IssueMonth == issueMonth);
    }
}