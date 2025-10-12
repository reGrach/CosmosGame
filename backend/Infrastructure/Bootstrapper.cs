using CosmosGame.Core.Services;
using CosmosGame.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Infrastructure;

public static class Bootstrapper
{
    public static IServiceCollection RegisterInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var connString = configuration.GetConnectionString("CosmosGameContext");
        ArgumentException.ThrowIfNullOrEmpty(connString, "ConnectionString");

        services.AddDbContextPool<CosmosGameContext>(opt => opt.UseNpgsql(connString).UseSnakeCaseNamingConvention());

        // Собираем все интерфейсы репозиториев с их реализациями
        var servicesWithImplementations = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(x => x.GetTypes())
            .Where(x => typeof(IService).IsAssignableFrom(x));

        servicesWithImplementations
            .Where(x => x.IsInterface && x.GetInterfaces().Length > 0)
            .Select(x => (ser: x, impl: servicesWithImplementations.Single(y => y.IsSealed && x.IsAssignableFrom(y))))
            .ToList()
            .ForEach(x => services.TryAddScoped(x.ser, x.impl));

        return services;
    }
}
