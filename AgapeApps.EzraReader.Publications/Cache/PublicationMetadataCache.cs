namespace AgapeApps.EzraReader.Publications.Cache;

public static class PublicationMetadataCache
{
    private static readonly Dictionary<PublicationType, PublicationMetadata> _cache;

    static PublicationMetadataCache()
    {
        _cache = new Dictionary<PublicationType, PublicationMetadata>();

        foreach (var type in Enum.GetValues<PublicationType>())
        {
            var field = typeof(PublicationType).GetField(type.ToString());

            if (field == null)
                continue;

            var symbolAttr = field.GetCustomAttribute<SymbolAttribute>();
            var categoryAttr = field.GetCustomAttribute<CategoryAttribute>();

            _cache[type] = new PublicationMetadata
            {
                Type = type,
                Symbol = symbolAttr?.Symbol ?? "",
                Category = categoryAttr?.Category ?? Category.Books
            };
        }
    }

    public static PublicationMetadata Get(PublicationType type)
        => _cache[type];

    public static IReadOnlyCollection<PublicationMetadata> GetAll()
        => _cache.Values;

    public static IReadOnlyList<PublicationMenu> PublicationMenuList()
        => _cache.Values
            .GroupBy(x => x.Category)
            .Select(g => new PublicationMenu
            {
                Category = g.Key,
                Items = g.Select(x => new PublicationMenuItem
                {
                    PublicationType = x.Type,
                    Symbol = x.Symbol
                }).ToList()
            })
            .ToList();
}