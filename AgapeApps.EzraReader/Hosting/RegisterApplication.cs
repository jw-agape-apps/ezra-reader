namespace AgapeApps.EzraReader.Hosting;

using System.Reflection;

internal static class RegisterApplicationBuilderExtensions
{
    public static MauiAppBuilder RegisterApplication(this MauiAppBuilder builder)
    {
        Log.Information($"RegisterApplication(builder)");

        builder.Services.AddSingleton<App>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<Bootstrapper>();
        builder.Services.AddScoped<INotificationHandler<ApplicationStartNotification>, ApplicationStartNotificationHandler>();
        builder.Services.AddScoped<INotificationHandler<ApplicationStopNotification>, ApplicationStopNotificationHandler>();

        builder.Services.AddSingleton<PublicationController>();
        builder.Services.AddSingleton<ReaderController>();

        builder.Services.AddCoreServices();
        builder.Services.AddPublicationsServices();

        builder.Services.AddMediatR(cfg =>
        {
            cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzkwNTUzNjAwIiwiaWF0IjoiMTc1OTA5ODYxOSIsImFjY291bnRfaWQiOiIwMTk5OTI3MjBiOGU3ZDVkODUzYTc0YTA4YzFjN2IwMiIsImN1c3RvbWVyX2lkIjoiY3RtXzAxazY5NzVoaDQya3drY3BzdGQ3MHh3Z2J3Iiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.G3-48y49yRdyZ6RhAd4wBS1BZpGM9MXfm9YcZVNfQWLghlOeQH4COxmiPRKKOSAjcDAi0Twv-E4uztSPXU4nKKnvU4ApKoRes733bgq8cKVOub-xM2NeoewgGV1Iumwa6IVbqgv_JFzbsmODpIFPzuMgGiW5mAKTj-3sSgp6WstHPsMjlCjGhJK5vz51Cew9h4jDU2o28-EWN98NJLP6CgZuEhshV_oy3Uco23DXHtIKpF3f80pd6Yf6LZ9w5rkia-FQ5hzOybRvdLEfZQ7WdlDZex9jIT856G7zKeW0ubbzz017ZvlZIjgQRXz-62lmb_jqfew7b85AqFzi1d_Xgw";
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
        });

        builder.Services.AddSingleton<IConnectivity>(Connectivity.Current);
        builder.Services.AddSingleton<ReaderInteropService>();

        return builder;
    }
}