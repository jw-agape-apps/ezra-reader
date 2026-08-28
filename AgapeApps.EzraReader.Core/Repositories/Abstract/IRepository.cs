namespace AgapeApps.EzraReader.Core.Repositories;

using System.Linq.Expressions;

public interface IRepository<T>
{
    List<T> GetAll(Expression<Func<T, bool>> predicate);

    T Get(Guid id);
    T Get(Expression<Func<T, bool>> predicate);

    int Insert(T item);

    int Update(T item);

    int Save(T item);

    int Delete(Guid id);

    void DeleteAll();
}