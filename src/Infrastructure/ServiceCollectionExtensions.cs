
using Madladelax.Application.Services.Publisher;
using Madladelax.Common.Utils;
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;
using Madladelax.Infrastructure.Auth;
using Madladelax.Infrastructure.Hash.Services;
using Madladelax.Infrastructure.Pipeline;
using Madladelax.Infrastructure.Publisher.RabbitMq;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace Madladelax.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Transient);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkBehaviour<,>));

        services.AddSingleton<IIdentityProvider, IdentityProvider>();
        services.AddSingleton<ICodeHasher, CodeHasher>();

        return services;
    }
}
