namespace AgapeApps.EzraReader.Core.Repositories;

internal sealed class FavoriteRepository
    : BaseRepository<FavoriteEntity>
{
    public FavoriteRepository(
        IDatabaseFactory databaseFactory)
        : base(databaseFactory, null)
    {
    }
}