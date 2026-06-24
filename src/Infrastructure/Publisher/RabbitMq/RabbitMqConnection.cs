
using RabbitMQ.Client;

namespace Madladelax.Infrastructure.Publisher.RabbitMq;

public interface IRabbitMqConnection : IAsyncDisposable
{
    IConnection Connection { get; }
    bool IsConnected { get; }
}

public sealed class RabbitMqConnection : IRabbitMqConnection
{
    private IConnection? _connection;

    public IConnection Connection => _connection
        ?? throw new InvalidOperationException("RabbitMQ connection is not initialized");

    public bool IsConnected => _connection?.IsOpen ?? false;

    public async Task InitializeAsync(IConnectionFactory factory)
    {
        _connection = await factory.CreateConnectionAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
