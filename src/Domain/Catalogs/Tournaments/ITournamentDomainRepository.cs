
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Catalogs.Tournaments;

public interface ITournamentDomainRepository : IDomainRepository<Tournament>
{
    public Task<Tournament?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken);
}
