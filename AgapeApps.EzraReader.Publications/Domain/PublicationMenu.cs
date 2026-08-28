namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class PublicationMenu
{
    public Category Category { get; init; }
    public List<PublicationMenuItem> Items { get; init; } = [];
}

public sealed class PublicationMenuItem
{
    public PublicationType PublicationType { get; init; }
    public string Symbol { get; init; }
}