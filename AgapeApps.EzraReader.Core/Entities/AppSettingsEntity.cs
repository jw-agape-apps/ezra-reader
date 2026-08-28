namespace AgapeApps.EzraReader.Core.Entities;

[Table("AppSettings")]
internal sealed class AppSettingsEntity : BaseEntity
{
    public string Name { get; set; }
    public string Value { get; set; }
}
