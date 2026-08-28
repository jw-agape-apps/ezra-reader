namespace AgapeApps.EzraReader.Hosting;

internal static class RegisterFontsBuilderExtensions
{
    public static MauiAppBuilder RegisterFonts(this MauiAppBuilder builder)
    {
        Log.Information($"RegisterFonts(builder)");

        builder.ConfigureFonts(fonts =>
        {
            fonts.AddFont("Arial.ttf", "Arial");
            fonts.AddFont("Bookerly-Regular.ttf", "BookerlyRegular");
            fonts.AddFont("Dyslexie-Regular.woff", "DyslexieRegular");
            fonts.AddFont("GaramondPro-Regular.otf", "GaramondProRegular");
            fonts.AddFont("Georgia-Regular.ttf", "GeorgiaRegular");
            fonts.AddFont("HelveticaNeue-Regular.otf", "HelveticaNeueRegular");
            fonts.AddFont("MauiMaterialAssets.ttf", "MauiMaterialAssets");
            fonts.AddFont("Merriweather-Regular.ttf", "MerriweatherRegular");
            fonts.AddFont("MinionPro-Regular.ttf", "MinionProRegular");
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("SyncFontIcons.ttf", "SyncFontIcons");
            fonts.AddFont("TisaPro-Regular.otf", "TisaProRegular");
        });
        return builder;
    }
}
