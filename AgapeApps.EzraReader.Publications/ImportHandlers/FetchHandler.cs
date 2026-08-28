namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[HandlerOrder(1)]

internal sealed class FetchHandler(
    HttpClient httpClient,
    IMultiTenantCache cache)
    : AbstractHandler(cache)
{
    public override bool CanHandle(Models.ImportContext context) =>
        context.ImportAction == ImportAction.Import &&
        !context.PublicationRequest.EPubFileExists &&
        context.IsValid &&
        context.PublicationRequest != null &&
        Settings.HasInternetConnection;

    public override async Task ExecuteAsync(Models.ImportContext context)
    {
        try
        {
            RaiseProgress("Fetching download URL");

            var request = context.PublicationRequest;

            Log.Information(
                "Fetching download URL for {PublicationType}-{Language}",
                request.PublicationType,
                request.LanguageCode);

            var downloadUrl = await FetchDownloadUrl(request);

            if (string.IsNullOrWhiteSpace(downloadUrl))
            {
                Log.Warning("No download URL returned for {Publication}", request);
                context.IsValid = false;
                return;
            }

            context.DownloadUrl = downloadUrl;
            context.Import.ImporterType = ImporterType.Fetch;

            Log.Information("Download URL resolved: {Url}", downloadUrl);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "FetchHandler failed");

            context.Import.Message = ex.Message;
            context.IsValid = false;

            RaiseProgress("Fetch download URL failed", -1);
        }
    }

    private async Task<string> FetchDownloadUrl(Publication publication)
    {
        using var response = await httpClient.GetAsync(publication.EpubOnline);

        if (!response.IsSuccessStatusCode)
        {
            Log.Warning(
                "JW CDN request failed: {StatusCode}",
                response.StatusCode);

            return null;
        }

        var json = response.Content.ReadAsStringAsync().Result;

        var result = JsonSerializer.Deserialize<PubMediaResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return result?
            .Files?
            .GetValueOrDefault(publication.LanguageCode.ToString())?
            .EPUB?
            .FirstOrDefault()?
            .File?
            .Url;
    }
}