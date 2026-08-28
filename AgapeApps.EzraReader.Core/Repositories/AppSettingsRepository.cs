namespace AgapeApps.EzraReader.Core.Repositories;

internal sealed class AppSettingsRepository
    : BaseRepository<AppSettingsEntity>,
      IAppSettingsRepository
{
    public AppSettingsRepository(
        IDatabaseFactory databaseFactory)
        : base(databaseFactory, null)
    { }

    public AppSettingsEntity GetByName(AppSettingsName name)
    {
        string nameValue = name.ToString();

        return Get(s => s.Name == nameValue);
    }
}