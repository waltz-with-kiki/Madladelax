
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Catalogs.Tournaments;

public sealed class Tournament : DomainEntity
{
    public string Name { get; private set; }
    public string? EventDate { get; private set; }
    public int? ExternalId { get; private set; }
    private Tournament(string name, int? externalId)
    {
        Name = name;
        EventDate = DateTime.Now.ToString();
        ExternalId = externalId;
    }

    public static Tournament Create(string name, int? externalId = null)
        => new Tournament(name, externalId);
}
