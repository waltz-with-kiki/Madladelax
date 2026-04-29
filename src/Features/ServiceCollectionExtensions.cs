
using Madladelax.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Madladelax.Features;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        return services.AddRepositories();
    }
}