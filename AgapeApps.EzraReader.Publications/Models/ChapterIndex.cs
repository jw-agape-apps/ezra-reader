namespace AgapeApps.EzraReader.Publications.Models;

public sealed class ChapterIndex
{
    public int ChapterNumber { get; init; }

    public TokenIndex[] Tokens { get; init; } = [];
}