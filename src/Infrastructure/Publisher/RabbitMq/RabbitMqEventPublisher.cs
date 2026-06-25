using Madladelax.Application.Services.Publisher;
using Madladelax.Application.Services.Publisher.Messages;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text.Json;

namespace Madladelax.Infrastructure.Publisher.RabbitMq;

public sealed class RabbitMqEventPublisher : IEventPublisher
{
    private readonly IChannel _channel;
    private readonly RabbitMqOptions _options;

    private RabbitMqEventPublisher(IChannel channel, RabbitMqOptions options)
    {
        _channel = channel;
        _options = options;
    }

    // Фабричный метод для async-инициализации
    public static async Task<RabbitMqEventPublisher> CreateAsync(IRabbitMqConnection connection,
        IOptions<RabbitMqOptions> opts)
    {
        var options = opts.Value;

        var channel = await connection.Connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: options.Exchange,
            type: ExchangeType.Direct,
            durable: true);

        await channel.QueueBindAsync(
            queue: "phone-auth-queue",
            exchange: options.Exchange,
            routingKey: "phone-verification");

        await channel.QueueBindAsync(
            queue: "email-auth-queue",
            exchange: options.Exchange,
            routingKey: "email-verification");

        return new RabbitMqEventPublisher(channel, options);
    }

    public async Task PublishAsync<T>(T @event, CancellationToken ct = default)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(@event);

        await _channel.BasicPublishAsync(
            exchange: _options.Exchange,
            routingKey: ResolveRoutingKey<T>(),
            body: body,
            cancellationToken: ct);
    }

    private static string ResolveRoutingKey<T>()
    {
        return typeof(T).Name switch
        {
            nameof(PhoneAuthMessage) => "phone-verification",
            nameof(GmailAuthMessage) => "email-verification",
            _ => throw new InvalidOperationException(
                $"Routing key not defined for message type: {typeof(T).Name}")
        };
    }

    public async ValueTask DisposeAsync()
    {
        await _channel.DisposeAsync();
    }
}
