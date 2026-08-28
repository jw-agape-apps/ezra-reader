namespace AgapeApps.EzraReader.Publications.ImportHandlers;

internal abstract class AbstractHandler(
    IMultiTenantCache cache)
    : IImportHandler
{
    protected readonly IMultiTenantCache Cache = cache;

    public event EventHandler<ImportProgressEventArgs> ProgressChanged;

    public abstract bool CanHandle(Models.ImportContext context);

    public abstract Task ExecuteAsync(Models.ImportContext context);

    protected void RaiseProgress(string message, int percent = -1)
    {
        ProgressChanged?.Invoke(
            this,
            new ImportProgressEventArgs(message, percent));
    }

    protected bool IsPublicationCached(Models.ImportContext context)
    {
        if (context.ImportAction == ImportAction.Import)
            return false;

        var tenant = Cache.GetTenant(
            context.PublicationRequest.LanguageCode);

        return tenant.Publications
            .GetAll()
            .Any(p =>
                p.PublicationType == context.PublicationType &&
                p.Issue == context.PublicationRequest.Issue);
    }
}