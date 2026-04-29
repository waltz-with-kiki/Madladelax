
using Madladelax.Common;
using Madladelax.Domain.Primitives.DomainAbstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Madladelax.DAL.Repositories;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services) =>
      services.AddDomainRepositories();

    private static IServiceCollection AddDomainRepositories(this IServiceCollection services) =>
        services.AddAllTypesAssignableMarkerInterfaceTo<IDomainRepository>(RepositoryAssemblyReference.Assembly,
            ServiceLifetime.Transient);
}
