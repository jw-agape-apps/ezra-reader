namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(3)]
internal sealed class UnzipHandler(
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    public override bool CanHandle(Models.ImportContext context) =>
        context.ImportAction == ImportAction.Import &&
        context.IsValid &&
        !string.IsNullOrWhiteSpace(context.PublicationRequest.EPubFilePath) &&
        File.Exists(context.PublicationRequest.EPubFilePath);

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Extracting EPUB");

            Log.Information(
                "Extracting EPUB {Path}",
                context.PublicationRequest.EPubFilePath);

            var targetFolder = CreateTargetFolder(context);

            PrepareTargetFolder(targetFolder);

            ZipFile.ExtractToDirectory(
                context.PublicationRequest.EPubFilePath,
                targetFolder,
                overwriteFiles: true);

            context.UnzippedFolder = targetFolder;

            Log.Information(
                "EPUB extracted to {Folder}",
                targetFolder);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "EPUB extraction failed");

            RaiseProgress("EPUB extraction failed", -1);

            context.IsValid = false;
        }
    }

    private static void PrepareTargetFolder(string folder)
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }

        Directory.CreateDirectory(folder);
    }

    private static string CreateTargetFolder(Models.ImportContext context)
    {
        var request = context.PublicationRequest;

        var folderName = request.Issue == null
            ? $"{request.PublicationType}_{request.LanguageCode}"
            : $"{request.PublicationType}_{request.LanguageCode}_{request.Issue.year:D4}{request.Issue.month:D2}";

        return Path.Combine(
            Settings.LocalFolder,
            "unzip",
            folderName);
    }
}