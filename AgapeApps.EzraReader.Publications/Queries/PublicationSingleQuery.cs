namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class PublicationSingleQuery(
    PublicationID id,
    PublicationType? publicationType = null,
    YearMonth issue = null)
    : IRequest<Publication?>
{
    public PublicationID ID { get; } = id;
    public PublicationType? PublicationType { get; } = publicationType;
    public YearMonth Issue { get; } = issue;
}

internal sealed class PublicationSingleQueryHandler(
    IPublicationRepository repository,
    IMultiTenantCache cache)
    : IRequestHandler<PublicationSingleQuery, Publication?>
{
    public async Task<Publication> Handle(
        PublicationSingleQuery request,
        CancellationToken cancellationToken)
    {
        var tenant = cache.GetTenant(Settings.LanguageCode);
        var cached = FindPublicationInCache(tenant, request);
        if (cached != null)
            return cached;

        var entity = LoadFromRepository(request);
        if (entity == null)
            return null;

        var publication = entity.ToDomain();

        tenant.Publications.Update(publication);

        return publication;
    }

    private static Publication FindPublicationInCache(
        TenantCache tenant,
        PublicationSingleQuery request)
    {
        if (!request.ID.IsEmpty)
        {
            return tenant.Publications.Get(request.ID);
        }

        var publications = tenant.Publications.GetAll();

        return publications.FirstOrDefault(p =>
            p.PublicationType == request.PublicationType &&
            p.Issue == request.Issue);
    }

    private PublicationEntity LoadFromRepository(
        PublicationSingleQuery request)
    {
        if (!request.ID.IsEmpty)
        {
            return repository.Get(request.ID.Value);
        }

        if (request.PublicationType.HasValue)
        {
            return repository.Get(
                request.PublicationType.Value,
                request.Issue);
        }

        return null;
    }
}