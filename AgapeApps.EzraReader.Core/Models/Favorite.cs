namespace AgapeApps.EzraReader.Core.Models;

public sealed class Favorite 
    : BaseDomain<FavoriteID>
{
    public LanguageCode LanguageCode { get; set; }
    public Guid PublicationID { get; set; }
}

public readonly struct FavoriteID : IEquatable<FavoriteID>
{
    public FavoriteID(Guid value) => Value = value;
    public Guid Value { get; }
    public bool IsEmpty => Value == Guid.Empty;
    public static FavoriteID New() => new FavoriteID(Guid.NewGuid());
    public static readonly FavoriteID Empty = new FavoriteID(Guid.Empty);
    public static bool operator ==(FavoriteID a, FavoriteID b) => a.Equals(b);
    public static bool operator !=(FavoriteID a, FavoriteID b) => !(a == b);
    public bool Equals(FavoriteID other) => Value.Equals(other.Value);
    public bool Equals(Guid other) => Value.Equals(other);
    public override bool Equals(object obj) => obj is FavoriteID other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
}