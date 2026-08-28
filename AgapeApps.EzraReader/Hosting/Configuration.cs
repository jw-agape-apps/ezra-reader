namespace AgapeApps.EzraReader.Hosting;

internal static class ConfigurationBuilderExtensions
{
    public static MauiAppBuilder ConfigureBaruch(this MauiAppBuilder builder)
    {
        /*
        builder.ConfigureAppConfiguration(c =>
        {
            c.AddJsonFile("appsettings.json");
            c.AddEnvironmentVariables();
        });
        */
        return builder;
    }
}
