namespace AgapeApps.EzraReader.Core.Repositories;

internal interface IAppSettingsRepository : IRepository<AppSettingsEntity>
{
    AppSettingsEntity GetByName(AppSettingsName name);
}