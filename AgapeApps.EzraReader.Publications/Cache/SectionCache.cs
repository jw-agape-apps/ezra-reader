namespace AgapeApps.EzraReader.Publications.Cache;

public static class SectionCache
{
    private static readonly Dictionary<ChapterID, Sections> _cache = [];

    public static void Add(ChapterID type, Sections sections)
        => _cache[type] = sections;

    public static Sections Get(ChapterID type)
        => _cache[type];

    public static IReadOnlyCollection<Sections> GetAll()
        => _cache.Values;
}