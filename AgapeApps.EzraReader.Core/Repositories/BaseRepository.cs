namespace AgapeApps.EzraReader.Core.Repositories;

using System.Linq.Expressions;

public abstract class BaseRepository<T> : IRepository<T>
    where T : class, IBaseEntity, new()
{
    private readonly IDatabaseFactory _databaseFactory;
    private readonly LanguageCode? _languageCode;

    protected BaseRepository(
        IDatabaseFactory databaseFactory,
        ILanguageContext languageContext)
    {
        _databaseFactory = databaseFactory;
        _languageCode = languageContext?.Current;

        using var connection = CreateConnection();
        connection.CreateTable<T>();
    }

    protected SQLiteConnection CreateConnection()
        => _databaseFactory.Create(_languageCode);

    protected SQLiteConnection Connection
        => CreateConnection();

    public List<T> GetAll(Expression<Func<T, bool>> predicate)
    {
        using var connection = CreateConnection();

        try
        {
            return connection.Table<T>()
                             .Where(predicate)
                             .ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error retrieving {typeof(T).Name}");
            throw;
        }
    }

    public T? Get(Guid id)
        => Get(x => x.ID == id);

    public T? Get(Expression<Func<T, bool>> predicate)
    {
        using var connection = CreateConnection();

        try
        {
            return connection.Table<T>()
                             .FirstOrDefault(predicate);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error retrieving {typeof(T).Name}");
            throw;
        }
    }

    public int Insert(T item)
    {
        using var connection = CreateConnection();

        try
        {
            return connection.Insert(item);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error inserting {typeof(T).Name}");
            throw;
        }
    }

    public int Update(T item)
    {
        using var connection = CreateConnection();

        try
        {
            return connection.Update(item);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error updating {typeof(T).Name}");
            throw;
        }
    }

    public int Save(T item)
        => Get(item.ID) == null ? Insert(item) : Update(item);

    public int Delete(Guid id)
    {
        using var connection = CreateConnection();

        try
        {
            return connection.Delete<T>(id);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error deleting {typeof(T).Name} ({id})");
            throw;
        }
    }

    public void DeleteAll()
    {
        using var connection = CreateConnection();

        try
        {
            connection.DeleteAll<T>();
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error deleting all {typeof(T).Name}");
            throw;
        }
    }
}