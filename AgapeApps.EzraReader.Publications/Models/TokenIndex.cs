namespace AgapeApps.EzraReader.Publications.Models;

public sealed class TokenIndex
{
    public string Word { get; init; }

    public int OrpIndex { get; init; }

    public int PauseMs { get; init; }
}