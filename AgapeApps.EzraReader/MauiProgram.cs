namespace AgapeApps.EzraReader;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() => CreateEzraReaderApp();
    private static MauiApp CreateEzraReaderApp()
    {
        var builder = MauiApp.CreateBuilder()
            .UseMauiApp<App>()
            .ConfigureSyncfusionCore()
            .ConfigureSyncfusionToolkit()
            .UseMauiCommunityToolkit()
            .UseMauiCommunityToolkitMarkup()
            .RegisterApplication()
            .RegisterPages()
            .RegisterViews()
            .RegisterPopups()
            .RegisterFonts();

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        AppServices.Init(builder.Services.BuildServiceProvider());
        Settings.SetLocalFolder(FileSystem.Current.AppDataDirectory);
        SetupLogging();

        return builder.Build();
    }

    private static void SetupLogging()
    {
        var loggingPath = System.IO.Path.Combine(
            Settings.LocalFolder, 
            "debugcode.txt");

        Log.Logger = new LoggerConfiguration()
            //.ReadFrom.Configuration(configuration)
            .MinimumLevel.Information()
            .WriteTo.Debug()
            .CreateLogger();
    }
}
