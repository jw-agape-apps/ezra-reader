namespace AgapeApps.EzraReader.Publications.Cache;

internal sealed class EpubAvailabilityCache
{
    private readonly Dictionary<string, EpubAvailability> _cache = new();

    public bool TryGet(string key, out EpubAvailability value)
        => _cache.TryGetValue(key, out value);

    public void Set(string key, EpubAvailability value)
        => _cache[key] = value;

    public static string Key(Publication publication)
        => $"{publication.PublicationType}-{publication.LanguageCode}";
}