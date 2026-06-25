using Madladelax.Infrastructure.Publisher.RabbitMq;
using RabbitMQ.Client;

namespace Madladelax.Host.HostedServices;

internal sealed class RabbitMqInitializer : IHostedService
{
    private readonly RabbitMqConnection _rabbitMqConnection;
    private readonly IConnectionFactory _factory;

    public RabbitMqInitializer(IRabbitMqConnection connection, IConnectionFactory factory)
    {
        _rabbitMqConnection = (RabbitMqConnection)connection;
        _factory = factory;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _rabbitMqConnection.InitializeAsync(_factory);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
