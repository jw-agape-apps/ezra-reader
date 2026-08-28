namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class Chapter 
    : BaseDomain<ChapterID>
{
    public PublicationID PublicationID { get; set; }
    public BookID? BookID { get; set; }
    public int Number { get; set; }
    public string Title { get; set; }
    public string DocumentName { get; set; }

    // references
    public List<Section> Sections { get; set; } = [];
    public List<string> StudyQuestions { get; set; } = [];

    public bool HasSections 
        => Sections != null && Sections.Count > 0;

    public override string ToString() 
        => $"{Number} - {Title}";
}

public readonly struct ChapterID : IEquatable<ChapterID>
{
    public ChapterID(Guid value) => Value = value;
    public Guid Value { get; }
    public bool IsEmpty => Value == Guid.Empty;

    public static ChapterID New() => new ChapterID(Guid.NewGuid());
    public static readonly ChapterID Empty = new ChapterID(Guid.Empty);

    public bool Equals(ChapterID other) => Value.Equals(other.Value);
    public bool Equals(Guid other) => Value.Equals(other);
    public override bool Equals(object obj) => obj is ChapterID other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
    public static bool operator ==(ChapterID a, ChapterID b) => a.Equals(b);
    public static bool operator !=(ChapterID a, ChapterID b) => !(a == b);
}
