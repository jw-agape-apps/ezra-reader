namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class Book 
    : BaseDomain<BookID>
{
    public PublicationID PublicationID { get; set; }
    public int Number { get; set; }
    public string Title { get; set; }


    // references
    public List<Chapter> Chapters { get; set; } = [];

    public override string ToString() => $"{Number} - {Title}";
}

public readonly struct BookID : IEquatable<BookID>
{
    public BookID(Guid value) => Value = value;
    public Guid Value { get; }
    public bool IsEmpty => Value == Guid.Empty;

    public static BookID New() => new BookID(Guid.NewGuid());
    public static readonly BookID Empty = new BookID(Guid.Empty);

    public bool Equals(BookID other) => Value.Equals(other.Value);
    public bool Equals(Guid other) => Value.Equals(other);
    public override bool Equals(object obj) => obj is BookID other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
    public static bool operator ==(BookID a, BookID b) => a.Equals(b);
    public static bool operator !=(BookID a, BookID b) => !(a == b);
}
