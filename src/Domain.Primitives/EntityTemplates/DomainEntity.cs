
using Domain.Primitives.EntityAnnotations;

namespace Domain.Primitives.EntityTemplates;

/// <summary>
/// Доменная сущность
/// </summary>
public abstract class DomainEntity : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}
