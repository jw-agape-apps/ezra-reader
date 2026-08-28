namespace AgapeApps.EzraReader.Publications.Domain;

public static class PublicationExtensions
{
    public static string Symbol(this PublicationType publication)
        => PublicationMetadataCache.Get(publication).Symbol;

    public static Category Category(this PublicationType publication)
        => PublicationMetadataCache.Get(publication).Category;
}