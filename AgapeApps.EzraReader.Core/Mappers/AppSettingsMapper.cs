namespace AgapeApps.EzraReader.Core.Mappers;

internal static class AppSettingsMapper
{
    public static AppSettingsEntity ToEntity(this AppSettings settings) =>
        settings == null ? null : new AppSettingsEntity
        {
            ID = settings.ID.Value,
            Name = settings.Name.ToString(),
            Value = settings.Value
        };

    public static AppSettings ToDomain(this AppSettingsEntity entity) =>
        entity == null ? null : new AppSettings
        {
            Name = Enum.TryParse(entity.Name, out AppSettingsName result) ? result : default,
            Value = entity.Value
        };
}
