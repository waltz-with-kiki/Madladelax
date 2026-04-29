
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Madladelax.DAL.Postgres;

public static class ServiceCollectionExtensions
{
    private const string ConnectionName = "MdlDatabase";
    public static IServiceCollection AddMDLContextPostgres(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppContextPostgres>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString(ConnectionName)
                                   ?? throw new InvalidOperationException(
                                       $"Не удалось получить строку подключения: {ConnectionName}");

            options.UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll);
            options.UseNpgsql(connectionString)
                .EnableSensitiveDataLogging();
        });

        return services;
    }
}
