namespace AgapeApps.EzraReader.Publications.Helpers;

using Scrutor;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPublicationsServices(
        this IServiceCollection services)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));

        Log.Information("Registering EzraReader Publications services");

        services.AddHttpClient();
        services.AddSingleton<IMultiTenantCache, MultiTenantCache>();
        services.AddSingleton<EpubAvailabilityCache>();
        services.AddSingleton<DownloadLock>();
        services.AddScoped<CacheWarmupService>();

        var assembly = typeof(ServiceCollectionExtensions).Assembly;

        RegisterDatabase(services);
        RegisterRepositories(services, assembly);
        RegisterHandlers(services, assembly);
        RegisterProcessors(services);
        RegisterNotifications(services, assembly);

        return services;
    }

    private static void RegisterDatabase(IServiceCollection services)
    {
        services.AddSingleton<IDatabaseFactory, DatabaseFactory>();
    }

    private static void RegisterRepositories(
        IServiceCollection services,
        Assembly assembly)
    {
        services.Scan(scan => scan
            .FromAssemblies(assembly)

            .AddClasses(classes => classes
                .Where(t => t.Name.EndsWith("Repository")), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());
    }

    private static void RegisterHandlers(
        IServiceCollection services,
        Assembly assembly)
    {
        services.Scan(scan => scan
            .FromAssemblies(assembly)

            // Commands + Queries (MediatR)
            .AddClasses(c => 
                c.AssignableTo(
                    typeof(IRequestHandler<,>)), 
                    publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.Scan(scan => scan
            .FromAssembliesOf(typeof(IImportHandler))

            .AddClasses(classes => classes
                .AssignableTo<IImportHandler>(), publicOnly: false)
                .AsImplementedInterfaces()
                .WithTransientLifetime());

        services.AddTransient<
            IRequestHandler<DownloadPublicationCommand>,
            DownloadPublicationCommandHandler>();
    }

    private static void RegisterProcessors(IServiceCollection services)
    {
        services.AddSingleton<ImportProcessor>();
        services.AddSingleton<ReadProcessor>();

        services.AddHostedService<PublicationReadWorker>();
    }

    private static void RegisterNotifications(
        IServiceCollection services,
        Assembly assembly)
    {
        services.Scan(scan => scan
            .FromAssemblies(assembly)

            .AddClasses(classes => classes
                .AssignableTo(typeof(INotificationHandler<>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithSingletonLifetime());
    }
}