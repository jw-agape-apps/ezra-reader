namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class TocEntry
{
    public string Href { get; init; }
    public string Title { get; set; }
    public int Order { get; set; }
}