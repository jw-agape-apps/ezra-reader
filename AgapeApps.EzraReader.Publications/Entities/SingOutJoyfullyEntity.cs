namespace AgapeApps.EzraReader.Publications.Entities;

[Table("SingOutJoyfully")]
internal sealed class SingOutJoyfullyEntity : BaseEntity
{
    public int Number { get; set; }
    public string NumberText { get; set; }
    public string Title { get; set; }
    [MaxLength(3)]
    public string LanguageCode { get; set; }
    public string Link { get; set; }
}
