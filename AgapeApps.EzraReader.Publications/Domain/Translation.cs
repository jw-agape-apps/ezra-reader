namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class Translation 
    : BaseDomain<TranslationID>
{
    public PublicationID PublicationID { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }
    public override string ToString() => $"{Key} = {Value}";
}

public readonly struct TranslationID : IEquatable<TranslationID>
{
    public TranslationID(Guid value) => Value = value;
    public Guid Value { get; }
    public bool IsEmpty => Value == Guid.Empty;

    public static TranslationID New() => new TranslationID(Guid.NewGuid());
    public static readonly TranslationID Empty = new TranslationID(Guid.Empty);

    public bool Equals(TranslationID other) => Value.Equals(other.Value);
    public bool Equals(Guid other) => Value.Equals(other);
    public override bool Equals(object obj) => obj is TranslationID other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
    public static bool operator ==(TranslationID a, TranslationID b) => a.Equals(b);
    public static bool operator !=(TranslationID a, TranslationID b) => !(a == b);
}
