using Madladelax.DAL.Postgres;
using Madladelax.Host.Infrastructure;
using Madladelax.BackgroundJobs;
using Madladelax.Features;
using Madladelax.BackgroundJobs.Parsing;
using Microsoft.AspNetCore.Authentication.Cookies;
using Madladelax.Application.Contracts.Auth.Services;
using Madladelax.Host.Infrastructure.Services;
using Madladelax.Infrastructure;

namespace Madladelax.Host;

internal sealed class Startup
{
    private readonly IConfiguration _configuration;
    public Startup(IConfiguration configuration) => _configuration = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddInfrastructure();
        services.AddApplicationLayer();
        services.AddMDLContextPostgres(_configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddMemoryCache();

        services.AddAuthorization();
        var google = _configuration.GetSection("Authentication:Google");

        services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        })
        .AddCookie()
        .AddGoogle(options =>
        {
            options.ClientId = google["ClientId"]!;
            options.ClientSecret = google["ClientSecretKey"]!;
            options.CallbackPath = "/api/v1/auth/signin-google";
            options.Scope.Add("email");
            options.Scope.Add("profile");
        });

        /*services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
        })
            .AddCookie()
            .AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
            {
                options.ClientId = google["ClientId"]!;
                options.ClientSecret = google["ClientSecret"]!;
            });*/


        services.AddControllers();

        services.AddScoped<MatchParser>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddSwaggerServices();

        services.AddBackgroundJobs(_configuration);
        services.AddHttpContextAccessor();
        services.AddEndpointsApiExplorer();

        ConfigureCors(services);
    }

    private static void ConfigureCors(IServiceCollection services)
    {
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod()));
    }

    public static void Configure(IApplicationBuilder app)
    {
        app.UseCors();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", Immutable.ProjectName);
            options.RoutePrefix = string.Empty;
        });

        app.UseEndpoints(options => options.MapControllers());
    }
}
