namespace AgapeApps.EzraReader.Core.Repositories;

internal sealed class ImportRepository
    : BaseRepository<ImportEntity>,
      IImportRepository
{
    public ImportRepository(
        IDatabaseFactory databaseFactory)
        : base(databaseFactory, null)
    { }

    public ImportEntity Get(string publication)
    {
        return Get(i => i.Publication == publication);
    }
}