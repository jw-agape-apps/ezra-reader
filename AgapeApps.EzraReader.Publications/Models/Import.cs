namespace AgapeApps.EzraReader.Publications.Models;

public sealed class Import 
    : BaseDomain<ImportID>
{
    public PublicationType PublicationType { get; set; }
    public LanguageCode LanguageCode { get; set; }
    public DateTime DateTime { get; } = DateTime.UtcNow;
    public ImporterType ImporterType { get; set; } = ImporterType.Fetch;
    public TimeSpan ProcessingTime { get; set; } = TimeSpan.Zero;
    public string Message { get; set; }
}

public readonly struct ImportID : IEquatable<ImportID>
{
    public ImportID(Guid value) => Value = value;
    public Guid Value { get; }
    public bool IsEmpty => Value == Guid.Empty;
    public static ImportID New() => new ImportID(Guid.NewGuid());
    public static readonly ImportID Empty = new ImportID(Guid.Empty);
    public static bool operator ==(ImportID a, ImportID b) => a.Equals(b);
    public static bool operator !=(ImportID a, ImportID b) => !(a == b);
    public bool Equals(ImportID other) => Value.Equals(other.Value);
    public bool Equals(Guid other) => Value.Equals(other);
    public override bool Equals(object obj) => obj is ImportID other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
}

