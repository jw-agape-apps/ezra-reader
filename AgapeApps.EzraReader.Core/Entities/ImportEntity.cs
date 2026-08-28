namespace AgapeApps.EzraReader.Core.Entities;

[Table("Import")]
internal sealed class ImportEntity : BaseEntity
{
    public string Publication { get; init; }
    public int ImporterTypeID { get; init; }
    public string LanguageCode { get; init; }
    public DateTime DateTime { get; init; }
    public TimeSpan ProcessingTime { get; init; }
    public string Message { get; set; }
}