
namespace Madladelax.Application.Services.Publisher;

public interface IEventPublisher
{
    public Task PublishAsync<T>(T @event, CancellationToken ct = default);
}
