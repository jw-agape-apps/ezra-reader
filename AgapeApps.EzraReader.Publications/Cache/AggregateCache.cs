namespace AgapeApps.EzraReader.Publications.Cache;

using System.Collections.Immutable;

internal sealed class AggregateCache<TId, TDomain>
    : IAggregateCache<TId, TDomain>
    where TId : notnull
    where TDomain : IDomainModel<TId>
{
    private ImmutableDictionary<TId, TDomain> _storage
        = ImmutableDictionary<TId, TDomain>.Empty;

    public TDomain? Get(TId id)
    {
        _storage.TryGetValue(id, out var value);
        return value;
    }

    public IReadOnlyList<TDomain> GetAll()
    {
        return _storage.Values.ToList();
    }

    public void Load(IEnumerable<TDomain> aggregates)
    {
        var builder = ImmutableDictionary.CreateBuilder<TId, TDomain>();

        foreach (var aggregate in aggregates)
        {
            builder[aggregate.ID] = aggregate;
        }

        _storage = builder.ToImmutable();
    }

    public void Update(TDomain aggregate)
    {
        _storage = _storage.SetItem(aggregate.ID, aggregate);
    }

    public void Remove(TId id)
    {
        _storage = _storage.Remove(id);
    }

    public void Clear()
    {
        _storage = ImmutableDictionary<TId, TDomain>.Empty;
    }
}