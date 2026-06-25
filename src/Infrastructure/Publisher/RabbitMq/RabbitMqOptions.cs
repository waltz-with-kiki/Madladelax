
namespace Madladelax.Infrastructure.Publisher.RabbitMq;

public sealed class RabbitMqOptions
{
    public string HostName { get; init; } = default!;
    public int Port { get; init; }
    public string UserName { get; init; } = default!;
    public string Password { get; init; } = default!;
    public string VirtualHost { get; init; } = default!;
    public string Exchange { get; init; } = default!;
}
