namespace AgapeApps.EzraReader.Publications;

public sealed class ReadProcessor
{
    private readonly HandlerPipeline _pipeline;
    private readonly IMultiTenantCache _cache;

    public event EventHandler<ImportProgressEventArgs> ProgressChanged;
    public event EventHandler<Publication> ReadCompleted;

    public ReadProcessor(
        IEnumerable<IImportHandler> handlers)
    {
        _cache = AppServices.Provider.GetRequiredService<IMultiTenantCache>();

        _pipeline = new HandlerPipeline(handlers);

        _pipeline.ProgressChanged += ForwardProgress;
    }

    public async Task<Publication?> ProcessReadAsync(Publication request)
    {
        var tenant = _cache.GetTenant(request.LanguageCode);

        var cached = tenant.Publications
            .GetAll()
            .FirstOrDefault(p =>
                p.PublicationType == request.PublicationType &&
                p.Issue == request.Issue);

        if (cached != null)
            return cached;

        var context = new Models.ImportContext(request)
        {
            ImportAction = ImportAction.Read
        };

        await _pipeline.ExecuteAsync(context);

        var result = context.PublicationResult;

        if (result != null)
        {
            var index = PublicationIndexer.Build(result);

            tenant.Index[result.ID] = index;

            CacheResult(tenant, result, context);
        }

        ReadCompleted?.Invoke(this, result);

        return result;
    }

    private static void CacheResult(
        TenantCache tenant,
        Publication publication,
        Models.ImportContext context)
    {
        tenant.Publications.Update(publication);

        foreach (var pair in context.Translation)
        {
            var translation = new Translation
            {
                PublicationID = publication.ID,
                Key = pair.Key,
                Value = pair.Value
            };

            tenant.Translations.Update(translation);
        }
    }

    private void ForwardProgress(
        object? sender,
        ImportProgressEventArgs e)
    {
        ProgressChanged?.Invoke(sender, e);
    }
}