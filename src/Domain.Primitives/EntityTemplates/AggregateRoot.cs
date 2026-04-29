
using Domain.Primitives.DomainAbstractions;

namespace Domain.Primitives.EntityTemplates;

public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Список доменных событий
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.ToList();

    /// <summary>
    /// Очистить доменные события
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Вызвать доменное событие
    /// </summary>
    /// <param name="domainEvent">Доменное событие</param>
    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
