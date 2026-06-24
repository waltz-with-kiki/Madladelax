
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Catalogs.Tournaments;

public interface ITournamentDomainRepository : IDomainRepository<Tournament>
{
    public Task<Tournament?> FindByExternalIdAsync(int externalId, CancellationToken cancellationToken);
}
