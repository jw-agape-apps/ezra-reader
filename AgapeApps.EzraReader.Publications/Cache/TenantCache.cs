namespace AgapeApps.EzraReader.Publications.Cache;

internal sealed class TenantCache
{
    public AggregateCache<PublicationID, Publication> Publications { get; } = new();

    public AggregateCache<TranslationID, Translation> Translations { get; } = new();

    public Dictionary<PublicationID, PublicationIndex> Index { get; } = new();
}

