namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class TranslationSingleQuery(
    PublicationID publicationID, string key)
    : IRequest<string>
{
    public PublicationID PublicationID { get; } = publicationID;
    public string Key { get; } = key;
}

internal sealed class TranslationSingleQueryHandler(
    ITranslationRepository repository,
    IMultiTenantCache cache)
    : IRequestHandler<TranslationSingleQuery, string?>
{
    public async Task<string?> Handle(
        TranslationSingleQuery request,
        CancellationToken cancellationToken)
    {
        var tenant = cache.GetTenant(Settings.LanguageCode);
        var cached = FindTranslationInCache(
            tenant,
            request.PublicationID,
            request.Key);

        if (cached != null)
            return cached;

        var entity = repository.Get(
            request.PublicationID,
            request.Key);
        if (entity == null)
            return null;

        var translation = entity.ToDomain();
        tenant.Translations.Update(translation);

        return translation.Value;
    }

    private static string FindTranslationInCache(
        TenantCache tenant,
        PublicationID publicationID,
        string key)
    {
        var translation = tenant.Translations
            .GetAll()
            .FirstOrDefault(t =>
                t.PublicationID == publicationID &&
                t.Key == key);

        return translation?.Value;
    }
}