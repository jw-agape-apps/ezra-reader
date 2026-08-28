namespace AgapeApps.EzraReader.Core.Entities;

[Table("Favorite")]
internal sealed class FavoriteEntity : BaseEntity
{
    public string LanguageCode { get; init; }
    public Guid PublicationID { get; init; }
}