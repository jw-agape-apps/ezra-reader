namespace AgapeApps.EzraReader.Publications.Cache;

internal interface IMultiTenantCache
{
    TenantCache GetTenant(LanguageCode languageCode);
    void ClearTenant(LanguageCode languageCode);
    void ClearAll();
}