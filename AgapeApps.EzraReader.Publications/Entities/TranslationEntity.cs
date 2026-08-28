namespace AgapeApps.EzraReader.Publications.Entities;

[Table("Translation")]
internal sealed class TranslationEntity : BaseEntity
{
    public Guid PublicationID { get; init; }
    public string Key { get; set; }
    public string Value { get; set; }
}
