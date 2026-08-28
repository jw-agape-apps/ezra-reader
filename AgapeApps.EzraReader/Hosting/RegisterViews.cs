namespace AgapeApps.EzraReader.Hosting;

internal static class RegisterViewsBuilderExtensions
{
    public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
    {
        Log.Information("RegisterViews(builder)");

        var assembly = typeof(RegisterViewsBuilderExtensions).Assembly;

        builder.Services.Scan(scan => scan
            .FromAssemblies(assembly)

            .AddClasses(classes => classes
                .AssignableTo<BaseContentView>(), publicOnly: false)
                .AsSelf()
                .WithTransientLifetime()

            .AddClasses(classes => classes
                .AssignableTo<ContentView>(), publicOnly: false)
                .AsSelf()
                .WithTransientLifetime());

        return builder;
    }
}