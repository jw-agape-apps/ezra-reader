namespace AgapeApps.EzraReader.Core.Models;

public static class AppServices
{
    public static IServiceProvider Provider { get; private set; }

    public static void Init(IServiceProvider provider)
    {
        Provider = provider;
    }
}
