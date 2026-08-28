namespace AgapeApps.EzraReader.Publications.ImportHandlers;

internal sealed class HandlerPipeline
{
    private readonly List<IImportHandler> _handlers;

    public event EventHandler<ImportProgressEventArgs> ProgressChanged;

    public HandlerPipeline(IEnumerable<IImportHandler> handlers)
    {
        _handlers = handlers
            .OrderBy(HandlerOrderResolver.GetOrder)
            .ToList();

        foreach (var handler in _handlers)
            handler.ProgressChanged += ForwardProgress;
    }

    public async Task ExecuteAsync(Models.ImportContext context)
    {
        foreach (var handler in _handlers)
        {
            if (!context.IsValid)
                break;

            if (!handler.CanHandle(context))
                continue;

            await handler.ExecuteAsync(context);
        }
    }

    private void ForwardProgress(
        object sender,
        ImportProgressEventArgs e)
    {
        ProgressChanged?.Invoke(sender, e);
    }
}