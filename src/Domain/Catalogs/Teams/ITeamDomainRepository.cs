
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Catalogs.Teams;

public interface ITeamDomainRepository : IDomainRepository<Team>
{
    public Task<Team?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken);
}
