namespace AgapeApps.EzraReader.Core.Helpers;

using System.Reflection;

internal static class ResourceStreamer
{
    public static Stream Read(LanguageCode languageCode, ResourceItem item)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var assemblyName = assembly.GetName().Name;
        var basePath = $"{assemblyName}.Data";

        var resourcePath = item switch
        {
            ResourceItem.Languages => $"{basePath}.Languages.xml",
            _ => $"{basePath}.{languageCode}.{item}.xml"
        };
        return assembly.GetManifestResourceStream(resourcePath);
    }
}
