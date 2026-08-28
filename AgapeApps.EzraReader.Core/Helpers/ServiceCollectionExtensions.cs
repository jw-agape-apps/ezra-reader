namespace AgapeApps.EzraReader.Core.Helpers;

using System.Reflection;
using Scrutor;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(
        this IServiceCollection services)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));

        Log.Information("Registering EzraReader Core services");

        services.AddSingleton<ILanguageContext, LanguageContext>();

        var assembly = typeof(ServiceCollectionExtensions).Assembly;

        RegisterDatabase(services);
        RegisterRepositories(services, assembly);
        RegisterServices(services, assembly);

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
                .AssignableTo(typeof(IRepository<>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());
    }

    private static void RegisterServices(
        IServiceCollection services,
        Assembly assembly)
    {
        services.Scan(scan => scan
            .FromAssemblies(assembly)

            .AddClasses(classes => classes
                .InNamespaces("AgapeApps.EzraReader.Core.Services"), publicOnly: false)
                .AsSelf()
                .WithTransientLifetime());
    }
}