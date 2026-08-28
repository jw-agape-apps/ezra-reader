namespace AgapeApps.EzraReader.Publications.Cache;

internal sealed class MultiTenantCache : IMultiTenantCache
{
    private readonly TenantCache[] _tenants;

    public MultiTenantCache()
    {
        int size = Enum.GetValues<LanguageCode>().Length;
        _tenants = new TenantCache[size];
    }

    public TenantCache GetTenant(LanguageCode languageCode)
    {
        int index = (int)languageCode;

        var tenant = _tenants[index];

        if (tenant != null)
            return tenant;

        tenant = new TenantCache();

        Interlocked.CompareExchange(
            ref _tenants[index],
            tenant,
            null);

        return _tenants[index];
    }

    public void ClearTenant(LanguageCode languageCode)
    {
        int index = (int)languageCode;
        _tenants[index] = null;
    }

    public void ClearAll()
    {
        Array.Clear(_tenants);
    }
}