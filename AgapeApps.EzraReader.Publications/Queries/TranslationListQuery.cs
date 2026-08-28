namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class TranslationListQuery(PublicationID publicationID)
    : IRequest<Dictionary<string, string>>
{
    public PublicationID PublicationID { get; } = publicationID;
}

internal sealed class TranslationListQueryHandler(
    ITranslationRepository repository,
    IMultiTenantCache cache)
    : IRequestHandler<TranslationListQuery, Dictionary<string, string>>
{
    public async Task<Dictionary<string, string>> Handle(
        TranslationListQuery request,
        CancellationToken cancellationToken)
    {
        var tenant = cache.GetTenant(Settings.LanguageCode);
        var cached = GetFromCache(tenant, request.PublicationID);
        if (cached.Count > 0)
            return cached;

        var entities = repository.GetAll(request.PublicationID);
        var translations = entities
            .Select(e => e.ToDomain())
            .ToDictionary(t => t.Key, t => t.Value);

        foreach (var entity in entities)
        {
            var domain = entity.ToDomain();
            tenant.Translations.Update(domain);
        }

        return translations;
    }

    private static Dictionary<string, string> GetFromCache(
        TenantCache tenant,
        PublicationID publicationID)
    {
        var cached = tenant.Translations.GetAll()
            .Where(t => t.PublicationID == publicationID)
            .ToList();

        if (cached.Count == 0)
            return [];

        return cached.ToDictionary(t => t.Key, t => t.Value);
    }
}