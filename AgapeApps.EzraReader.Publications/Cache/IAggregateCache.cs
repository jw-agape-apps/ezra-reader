namespace AgapeApps.EzraReader.Publications.Cache;

internal interface IAggregateCache<TId, TDomain>
    where TId : notnull
    where TDomain : IDomainModel<TId>
{
    TDomain? Get(TId id);

    IReadOnlyList<TDomain> GetAll();

    void Load(IEnumerable<TDomain> aggregates);

    void Update(TDomain aggregate);

    void Remove(TId id);

    void Clear();
}