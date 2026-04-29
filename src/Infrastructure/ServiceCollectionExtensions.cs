
using Microsoft.Extensions.DependencyInjection;

namespace Madladelax.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Transient);

        return services;
    }
}
