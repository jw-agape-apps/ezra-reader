namespace AgapeApps.EzraReader.Publications.Models;

public sealed class ImportContext
{
    public ImportContext(Publication publicationRequest)
    {
        PublicationRequest = publicationRequest;

        Import = new Import
        {
            PublicationType = publicationRequest.PublicationType,
            LanguageCode = publicationRequest.LanguageCode
        };
    }

    // input
    public Publication PublicationRequest { get; }

    // output
    public Publication PublicationResult { get; set; } = new();

    // import state
    public ImportAction ImportAction { get; set; }

    public bool IsValid { get; set; } = true;

    public bool LocalEpubExists { get; set; }

    // download / filesystem
    public string DownloadUrl { get; set; } = string.Empty;

    public string UnzippedFolder { get; set; } = string.Empty;

    // epub structure
    public List<TocEntry> Toc { get; set; } = [];

    // raw html documents
    public Dictionary<string, string> HtmlDocuments { get; set; } =
        new(StringComparer.Ordinal);

    // books (used for bible)
    public Dictionary<string, Dictionary<string, string>> Books { get; } =
        new(StringComparer.Ordinal);

    // translations (bible headers etc.)
    public Dictionary<string, string> Translation { get; set; } =
        new(StringComparer.Ordinal);

    // metadata shortcuts
    public PublicationType PublicationType =>
        PublicationRequest.PublicationType;

    public bool HasBooks =>
        PublicationRequest.Books.Any();

    public bool IsNewWorldTranslation =>
        PublicationType == PublicationType.NewWorldTranslation;

    // import logging / metrics
    public Import Import { get; }

    // helper properties
    public int DocumentCount => HtmlDocuments.Count;

    public int BookCount => Books.Count;
}