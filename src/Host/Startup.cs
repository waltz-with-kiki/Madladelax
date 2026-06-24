using Madladelax.DAL.Postgres;
using Madladelax.Host.Infrastructure;
using Madladelax.BackgroundJobs;
using Madladelax.Features;
using Madladelax.BackgroundJobs.Parsing;
using Microsoft.AspNetCore.Authentication.Cookies;
using Madladelax.Host.Infrastructure.Services;
using Madladelax.Infrastructure;
using RabbitMQ.Client;
using Madladelax.Infrastructure.Publisher.RabbitMq;
using Madladelax.Host.HostedServices;
using Madladelax.Application.Services.Publisher;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Madladelax.Application.Auth.Services;
using Madladelax.Domain.Authentication.Services.Interfaces;
using Madladelax.Domain.Authentication.Services;
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;
using Madladelax.Domain.Authentication.PhoneCode.Services;
using Microsoft.Extensions.Options;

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
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPhoneCodeService, PhoneCodeService>();
        services.AddScoped<IPhoneCodeKeyService, PhoneCodeKeyService>();

        services.AddAuthorization();

        var key = Encoding.ASCII.GetBytes(_configuration.GetValue<string>("Jwt:Key") ??
                                          throw new AggregateException("Не указан Jwt:Key"));

        var issuer = _configuration.GetValue<string>("Jwt:Issuer")
            ?? throw new ConfigurationException("Не указан Jwt:Issuer в конфигурации");

        services.AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(x =>
        {
            x.RequireHttpsMetadata = false;
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = false
            };
            x.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                },
                OnTokenValidated = context =>
                {
                    var tokenType = context.Principal?.FindFirst("token_type")?.Value;

                    if (tokenType != "access")
                    {
                        context.Fail("Token is not an access token.");
                    }

                    return Task.CompletedTask;
                },
                OnChallenge = context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }
            };
        });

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

        services.Configure<RabbitMqOptions>(
                _configuration.GetSection("Publishers:RabbitMq"));

        services.AddSingleton<IConnectionFactory>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
            return new ConnectionFactory
            {
                HostName = options.HostName,
                Port = options.Port,
                UserName = options.UserName,
                Password = options.Password,
                VirtualHost = options.VirtualHost
            };
        });

        services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
        services.AddHostedService<RabbitMqInitializer>();

        services.AddSingleton<IEventPublisher>(sp =>
            RabbitMqEventPublisher.CreateAsync(
                sp.GetRequiredService<IRabbitMqConnection>(),
                sp.GetRequiredService<IOptions<RabbitMqOptions>>()
            ).GetAwaiter().GetResult());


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
