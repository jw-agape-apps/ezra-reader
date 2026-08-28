namespace AgapeApps.EzraReader.Core.Repositories;

internal interface IImportRepository : IRepository<ImportEntity>
{
    ImportEntity Get(string publication);
}