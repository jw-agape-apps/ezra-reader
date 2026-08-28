namespace AgapeApps.EzraReader.Publications;

public sealed class ImportProcessor
{
    private readonly HandlerPipeline _pipeline;

    public event EventHandler<ImportProgressEventArgs> ProgressChanged;

    public ImportProcessor(IEnumerable<IImportHandler> handlers)
    {
        _pipeline = new HandlerPipeline(handlers);

        _pipeline.ProgressChanged += ForwardProgress;
    }

    public async Task<Publication> ProcessImportAsync(Publication request)
    {
        var context = new Models.ImportContext(request)
        {
            ImportAction = ImportAction.Import
        };

        await _pipeline.ExecuteAsync(context);

        return context.PublicationRequest;
    }

    private void ForwardProgress(object sender, ImportProgressEventArgs e)
    {
        ProgressChanged?.Invoke(sender, e);
    }
}