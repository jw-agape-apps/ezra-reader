namespace AgapeApps.EzraReader.Core.Models;

internal sealed class LanguageContext : ILanguageContext
{
    public LanguageCode Current => Settings.LanguageCode;
}