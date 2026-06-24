
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Catalogs.Skins.Prices;

public sealed class Price : DomainEntity
{
    public Guid SkinId { get; private set; }
    public decimal Value { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
}
