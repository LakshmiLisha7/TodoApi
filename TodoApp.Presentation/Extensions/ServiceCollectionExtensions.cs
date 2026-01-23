using Scrutor;
using TodoApp.Infrastructure.Persistence;

namespace TodoApp.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddSingleton(
            new DbConnectionFactory(
                config.GetConnectionString("Default")!));

        services.Scan(scan => scan
            .FromAssemblies(typeof(TodoApp.Infrastructure.Repositories.TodoRepository).Assembly)
            .AddClasses()
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}
