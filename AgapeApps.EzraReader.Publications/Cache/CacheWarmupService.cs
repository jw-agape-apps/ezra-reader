namespace AgapeApps.EzraReader.Publications.Cache;

internal sealed class CacheWarmupService(
    IMediator mediator,
    IMultiTenantCache cache,
    EpubAvailabilityCache availabilityCache)
{
    public async Task Warmup(LanguageCode language)
    {
        var tenant = cache.GetTenant(language);

        var publications = await mediator.Send(
            new PublicationListQuery());

        tenant.Publications.Load(publications);

        foreach (var publication in publications)
        {
            var key = EpubAvailabilityCache.Key(publication);

            if (availabilityCache.TryGet(key, out var availability) &&
                availability == EpubAvailability.LocalAvailable &&
                publication.Chapters.Any(c => !c.HasSections))
            {
                await mediator.Send(
                    new DownloadPublicationCommand(
                        publication,
                        skipExists: false));
            }
        }
    }
}