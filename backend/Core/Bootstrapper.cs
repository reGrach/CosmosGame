using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CosmosGame;

public static class Bootstrapper
{
    public static IServiceCollection RegisterCore(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }
}
