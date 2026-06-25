
using Madladelax.Application.Services;
using Madladelax.Common;
using Madladelax.DAL.Repositories.Authentication;
using Madladelax.Domain.Authentication.Users.Login;
using Madladelax.Domain.Primitives.DomainAbstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Madladelax.DAL.Repositories;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services) =>
      services.AddDomainRepositories().AddScoped<IDbUnitOfWork, DbUnitOfWork>()
        .AddScoped<IAuditExclusionRegistry, AuditExclusionRegistry>()
        .AddTransient<ILoginRepository, LoginRepository>();

    private static IServiceCollection AddDomainRepositories(this IServiceCollection services) =>
        services.AddAllTypesAssignableMarkerInterfaceTo<IDomainRepository>(RepositoryAssemblyReference.Assembly,
            ServiceLifetime.Transient);
}
