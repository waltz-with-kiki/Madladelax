
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Betting.BetSessions;

public interface IBetSessionDomainRepository : IDomainRepository<BetSession>
{
    public Task<List<int>?> GetExternalIdsByGameAsync(Guid gameId, CancellationToken cancellationToken);
}
