namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class PublicationMetadata
{
    public PublicationType Type { get; init; }

    public string Symbol { get; init; }

    public Category Category { get; init; }
}