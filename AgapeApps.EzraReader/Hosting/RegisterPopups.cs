namespace AgapeApps.EzraReader.Hosting;

internal static class RegisterPopupsBuilderExtensions
{
    public static MauiAppBuilder RegisterPopups(this MauiAppBuilder builder)
    {
        Log.Information($"RegisterPopups(builder)");

        builder.Services.AddTransient<PublicationReadPopup>();

        return builder;
    }
}