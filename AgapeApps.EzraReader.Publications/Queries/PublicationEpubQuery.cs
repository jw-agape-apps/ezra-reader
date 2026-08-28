namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class PublicationEpubQuery(
    Publication publication)
    : IRequest<PublicationEpub>
{
    public Publication Publication { get; } = publication;
}

internal sealed class PublicationEpubQueryHandler(
    IHttpClientFactory httpClientFactory,
    IMediator mediator)
    : IRequestHandler<PublicationEpubQuery, PublicationEpub>
{
    private readonly HttpClient _httpClient =
        httpClientFactory.CreateClient();

    public async Task<PublicationEpub> Handle(
        PublicationEpubQuery request,
        CancellationToken cancellationToken)
    {
        PublicationEpub publicationEpub = new();

        var localAvailable = request.Publication.EPubFileExists;
        if (localAvailable)
        {
            publicationEpub.Title = (await mediator.Send(
                new PublicationSingleQuery(
                    request.Publication.ID,
                    request.Publication.PublicationType,
                    request.Publication.Issue),
                cancellationToken)) 
                ?.Title 
                ?? request.Publication.PublicationType.ToString();

            publicationEpub.Availability = EpubAvailability.LocalAvailable;
            return publicationEpub;
        }

        var (url, title) = await FetchDownload(
            request.Publication,
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(url))
        {
            publicationEpub.Title = title;
            publicationEpub.Availability = EpubAvailability.EpubUrlAvailable;
            return publicationEpub;
        }

        publicationEpub.Availability = EpubAvailability.NotAvailable;
        return publicationEpub;
    }

    private async Task<(string?, string?)> FetchDownload(
        Publication publication,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response =
                await _httpClient.GetAsync(
                    publication.EpubOnline, 
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                Log.Warning(
                    "JW CDN request failed: {StatusCode}",
                    response.StatusCode);

                return (null, null);
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            var result = JsonSerializer.Deserialize<PubMediaResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            var url = result?
                .Files?
                .GetValueOrDefault(publication.LanguageCode.ToString())?
                .EPUB?
                .FirstOrDefault()?
                .File?
                .Url;

            var title = result?
                .PubName;

            return (url, title);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error fetching publication media URL");
            return (null, null);
        }
    }
}