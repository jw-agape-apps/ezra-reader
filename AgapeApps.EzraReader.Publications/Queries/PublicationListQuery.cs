namespace AgapeApps.EzraReader.Publications.Queries;


public sealed class PublicationListQuery : IRequest<List<Publication>>
{
    public PublicationType? PublicationType { get; }
    public Category? Category { get; }

    public PublicationListQuery(PublicationType publicationType)
    {
        PublicationType = publicationType;
        Category = null;
    }

    public PublicationListQuery(Category category)
    {
        PublicationType = null;
        Category = category;
    }

    public PublicationListQuery()
    {
        PublicationType = null;
        Category = null;
    }
}

internal sealed class PublicationListQueryHandler(
    IPublicationRepository repository,
    IMultiTenantCache cache)
    : IRequestHandler<PublicationListQuery, List<Publication>>
{
    public async Task<List<Publication>> Handle(
        PublicationListQuery request,
        CancellationToken cancellationToken)
    {
        var tenant = cache.GetTenant(Settings.LanguageCode);
        var cached = tenant.Publications.GetAll();

        var publications = ApplyFilter(cached, request);
        if (publications.Count > 0)
            return publications;

        var entities = await LoadFromRepository(request);
        publications = entities
            .Select(e => e.ToDomain())
            .ToList();

        tenant.Publications.Load(publications);

        return ApplyFilter(publications, request);
    }

    private static List<Publication> ApplyFilter(
        IEnumerable<Publication> publications,
        PublicationListQuery request)
    {
        var query = publications;

        if (request.PublicationType.HasValue)
        {
            query = query.Where(p =>
                p.PublicationType == request.PublicationType.Value);
        }

        if (request.Category.HasValue)
        {
            query = query.Where(p =>
                p.PublicationType.Category() == request.Category.Value);
        }

        return query.ToList();
    }

    private Task<List<PublicationEntity>> LoadFromRepository(
        PublicationListQuery request)
    {
        if (request.PublicationType.HasValue)
        {
            return Task.FromResult(
                repository.GetAll(request.PublicationType.Value));
        }

        return Task.FromResult(
            repository.GetAll(e => true));
    }
}
