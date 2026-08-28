namespace AgapeApps.EzraReader.Publications.ImportHandlers;

public interface IImportHandler
{
    event EventHandler<ImportProgressEventArgs>? ProgressChanged;

    bool CanHandle(Models.ImportContext context);

    Task ExecuteAsync(Models.ImportContext context);
}