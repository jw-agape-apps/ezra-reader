namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(7)]
internal sealed class CleanupHandler(
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    public override bool CanHandle(Models.ImportContext context) =>
        context.IsValid &&
        !string.IsNullOrWhiteSpace(context.UnzippedFolder);

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Cleaning temporary files");

            var folder = context.UnzippedFolder;

            if (!Directory.Exists(folder))
                return;

            Log.Information("Removing temporary folder {Folder}", folder);

            Directory.Delete(folder, recursive: true);

            Log.Information("Cleanup completed");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Cleanup failed");
            RaiseProgress("Cleanup failed", -1);

            // cleanup failure should not break the pipeline
        }
    }
}