namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class Publication 
    : BaseDomain<PublicationID>
{
    public PublicationType PublicationType { get; set; }
    public LanguageCode LanguageCode { get; set; }
    public YearMonth Issue {  get; set; }
    public string Title { get; set; }
    public string ImageUrl { get; set; }

    // references
    public List<Book> Books { get; set; } = [];
    public List<Chapter> Chapters { get; set; } = [];

    // Helpers
    public string EpubOnline =>
        Issue == null
            ? Constants.JW_CDN +
              $"output=json&pub={PublicationType.Symbol()}" +
              $"&fileformat=EPUB&alllangs=0&langwritten={LanguageCode}"
            : $"{Constants.JW_CDN}issue={Issue.year}{Issue.month:D2}&" +
              $"output=json&pub={PublicationType.Symbol()}" +
              $"&fileformat=EPUB&alllangs=0&langwritten={LanguageCode}";

    public string EPubName =>
        Issue == null
            ? $"{PublicationType}_{LanguageCode}.epub"
            : $"{PublicationType}_{LanguageCode}_{Issue.year:D4}{Issue.month:D2}.epub";

    public string EPubFilePath =>
        Path.Combine(
            Settings.LocalFolder,
            "epubs",
            EPubName);

    public bool EPubFileExists =>
        File.Exists(EPubFilePath);

    public override string ToString() => $"{PublicationType}: {Title}";

    public string YearText => Issue?.year.ToString() ?? string.Empty;

    public string TitleType =>
        string.IsNullOrWhiteSpace(Title)
            ? PublicationType.ToString()
            : $"{Title} ({PublicationType.Symbol()})";

    public string ImageUrlFallback =>
        !string.IsNullOrWhiteSpace(ImageUrl)
            ? ImageUrl
            : $"{Constants.WOL_IMG}{PublicationType.Symbol()}/E/wpub/{PublicationType.Symbol()}_E_lg.jpg";
}

public readonly struct PublicationID : IEquatable<PublicationID>
{
    public PublicationID(Guid value) => Value = value;
    public Guid Value { get; }
    public bool IsEmpty => Value == Guid.Empty;

    public static PublicationID New() => new PublicationID(Guid.NewGuid());
    public static readonly PublicationID Empty = new PublicationID(Guid.Empty);

    public bool Equals(PublicationID other) => Value.Equals(other.Value);
    public bool Equals(Guid other) => Value.Equals(other);
    public override bool Equals(object obj) => obj is PublicationID other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
    public static bool operator ==(PublicationID a, PublicationID b) => a.Equals(b);
    public static bool operator !=(PublicationID a, PublicationID b) => !(a == b);
}
