namespace AgapeApps.EzraReader.Publications.Commands;

public sealed class DownloadPublicationCommand(
        Publication publication,
        bool skipExists = true,
        IProgress<double> progress = null) 
    : IRequest
{
    public Publication Publication { get; } = publication;

    public bool SkipExists { get; } = skipExists;

    public IProgress<double> Progress { get; } = progress;
}

internal sealed class DownloadPublicationCommandHandler(
    IHttpClientFactory httpClientFactory,
    ImportProcessor importProcessor,
    DownloadLock downloadLock)
    : IRequestHandler<DownloadPublicationCommand>
{
    private readonly HttpClient _httpClient =
        httpClientFactory.CreateClient();

    public async Task Handle(
        DownloadPublicationCommand request,
        CancellationToken cancellationToken)
    {
        var publication = request.Publication;

        if (request.SkipExists && publication.EPubFileExists)
        {
            Log.Information(
                "Publication already downloaded: {Publication}",
                publication.PublicationType);

            return;
        }

        if (!downloadLock.TryStart(publication.PublicationType))
        {
            Log.Information(
                "Download already running for {Publication}",
                publication.PublicationType);

            return;
        }

        try
        {
            await importProcessor.ProcessImportAsync(publication);
        }
        finally
        {
            downloadLock.Complete(publication.PublicationType);
        }
    }


    private async Task DownloadFile(
        string url,
        string filePath,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(
            url,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var totalBytes = response.Content.Headers.ContentLength ?? -1L;

        await using var contentStream =
            await response.Content.ReadAsStreamAsync(cancellationToken);

        await using var fileStream = File.Create(filePath);

        var buffer = new byte[81920];
        long totalRead = 0;

        while (true)
        {
            var bytesRead = await contentStream.ReadAsync(
                buffer,
                cancellationToken);

            if (bytesRead == 0)
                break;

            await fileStream.WriteAsync(
                buffer.AsMemory(0, bytesRead),
                cancellationToken);

            totalRead += bytesRead;

            if (totalBytes > 0)
            {
                var percent =
                    (double)totalRead / totalBytes * 100;

                progress?.Report(percent);
            }
        }

        progress?.Report(100);
    }
}