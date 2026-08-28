namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(2)]
internal sealed class DownloadHandler(
    HttpClient httpClient,
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    public override bool CanHandle(Models.ImportContext context) =>
        context.ImportAction == ImportAction.Import &&
        !context.PublicationRequest.EPubFileExists &&
        context.IsValid &&
        !string.IsNullOrWhiteSpace(context.DownloadUrl) &&
        Settings.HasInternetConnection;

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Downloading publication");

            var request = context.PublicationRequest;

            Log.Information(
                "Downloading {PublicationType}-{LanguageCode} from {Url}",
                request.PublicationType,
                request.LanguageCode,
                context.DownloadUrl);

            if (! request.EPubFileExists)
            {
                EnsureDownloadFolder();
                await DownloadFile(
                    context.DownloadUrl, 
                    request.EPubFilePath);
            }

            context.Import.ImporterType = ImporterType.Download;

            RaiseProgress("Download completed");

            Log.Information("EPUB stored at {Path}", request.EPubFilePath);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Download failed");
            RaiseProgress("Download failed", -1);
            context.IsValid = false;
        }
    }

    private static void EnsureDownloadFolder()
    {
        if (!Directory.Exists(Settings.LocalFolder))
        {
            Log.Information(
                "Creating download folder {Folder}",
                Settings.LocalFolder);

            Directory.CreateDirectory(Settings.LocalFolder);
        }
    }

    private async Task DownloadFile(string url, string filePath)
    {
        using var response =
            await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

        response.EnsureSuccessStatusCode();

        using var networkStream = await response.Content.ReadAsStreamAsync();

        using var fileStream = new FileStream(
            filePath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: false);

        networkStream.CopyTo(fileStream);
    }
}