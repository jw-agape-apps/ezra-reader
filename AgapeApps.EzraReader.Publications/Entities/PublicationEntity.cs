namespace AgapeApps.EzraReader.Publications.Entities;

[Table("Publication")]
internal sealed class PublicationEntity : BaseEntity
{
    public int PublicationTypeID { get; init; }
    public string LanguageCode { get; init; }
    public string Title { get; init; }
    public int? IssueYear { get; init; }
    public int? IssueMonth { get; init; }
}
