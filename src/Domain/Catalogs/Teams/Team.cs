
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Catalogs.Teams;

public sealed class Team : DomainEntity
{
    public string Name { get; private set; }
    public string? EmblemAddress { get; private set; }
    public int? ExternalId { get; private set; }
    private Team(string name, string? emblemAddress, int? externalId)
    {
        Name = name;
        EmblemAddress = emblemAddress;
        ExternalId = externalId;
    }

    public static Team Create(string name, string? emblemAddress = null, int? externalId = null) =>
        new Team(name, emblemAddress, externalId);
}
