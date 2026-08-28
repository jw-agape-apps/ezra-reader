namespace AgapeApps.EzraReader.Publications.Models;

public sealed class PublicationIndex
{
    public Publication Publication { get; init; }

    public Dictionary<int, Chapter> Chapters { get; } = [];

    public Dictionary<int, List<WordToken>> Tokens { get; } = [];
}