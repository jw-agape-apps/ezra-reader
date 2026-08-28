namespace AgapeApps.EzraReader.Hosting;

internal static class RegisterPagesBuilderExtensions
{
    public static MauiAppBuilder RegisterPages(this MauiAppBuilder builder)
    {
        Log.Information($"RegisterPages(builder)");

        builder.Services.AddSingleton<BiblePage>();
        builder.Services.AddSingleton<BooksPage>();
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<LiteraturePage>();
        builder.Services.AddTransient<ReaderPage>();
        builder.Services.AddTransient<HelpPage>();

        return builder;
    }
}
