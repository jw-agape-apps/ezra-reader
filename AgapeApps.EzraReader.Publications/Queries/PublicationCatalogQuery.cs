namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class PublicationCatalogQuery (
    Category category)
    : IRequest<List<Publication>>
{
    public Category Category { get; } = category;
}

internal sealed class PublicationCatalogQueryHandler(
    IMediator mediator,
    EpubAvailabilityCache cache)
    : IRequestHandler<PublicationCatalogQuery, List<Publication>>
{
    private readonly IMediator _mediator = mediator;
    private readonly EpubAvailabilityCache _cache = cache;

    public async Task<List<Publication>> Handle(
        PublicationCatalogQuery request,
        CancellationToken cancellationToken)
    {
        var semaphore = new SemaphoreSlim(8); // throttle
        var tasks = new List<Task<Publication>>();

        foreach (var type in Enum.GetValues<PublicationType>())
        {
            if (type.Category() != request.Category)
                continue;

            var publication = new Publication
            {
                PublicationType = type,
                LanguageCode = Settings.LanguageCode,
                Title = type.ToString(),
            };

            tasks.Add(CheckAvailability(
                publication, 
                semaphore, 
                cancellationToken));
        }

        var results = await Task.WhenAll(tasks);

        var availablePublications = results
            .Where(p => p != null)
            .ToList();

        foreach (var publication in availablePublications)
        {
            var key = EpubAvailabilityCache.Key(publication);
            if (_cache.TryGet(key, out var availability) && 
                availability == EpubAvailability.LocalAvailable)
            {
                publication.Chapters = await mediator.Send(
                    new ChapterListQuery(publication));
            }
        }

        return availablePublications;
    }

    private async Task<Publication> CheckAvailability(
        Publication publication,
        SemaphoreSlim semaphore,
        CancellationToken cancellationToken)
    {
        var key = EpubAvailabilityCache.Key(publication);

        if (_cache.TryGet(key, out var cached))
        {
            return cached == EpubAvailability.NotAvailable
                ? null
                : publication;
        }

        await semaphore.WaitAsync(cancellationToken);

        try
        {
            var availability = await _mediator.Send(
                new PublicationEpubQuery(publication),
                cancellationToken);

            _cache.Set(key, availability.Availability);

            publication.Title = availability.Title;

            return availability.Availability == EpubAvailability.NotAvailable
                ? null
                : publication;
        }
        finally
        {
            semaphore.Release();
        }
    }
}
