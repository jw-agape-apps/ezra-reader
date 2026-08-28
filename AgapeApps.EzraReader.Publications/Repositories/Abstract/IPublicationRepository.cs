namespace AgapeApps.EzraReader.Publications.Repositories;

internal interface IPublicationRepository : IRepository<PublicationEntity>
{
    List<PublicationEntity> GetAll(PublicationType publicationType);

    PublicationEntity Get(PublicationType publicationType, YearMonth issue);
}