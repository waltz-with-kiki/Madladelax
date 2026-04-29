
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Catalogs.Teams;

public sealed class Team : DomainEntity
{
    public string Name { get; private set; }
    public string? EmblemAddress { get; private set; }
    public string? ExternalId { get; private set; }
    private Team(string name, string? emblemAddress, string? externalId)
    {
        Name = name;
        EmblemAddress = emblemAddress;
        ExternalId = externalId;
    }

    public static Team Create(string name, string? emblemAddress = null, string? externalId = null) =>
        new Team(name, emblemAddress, externalId);
}
