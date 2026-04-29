
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Betting.BetSessions;

public interface IBetSessionDomainRepository : IDomainRepository<BetSession>
{
    public Task<List<string>> GetExternalIdsByGameAsync(Guid gameId, CancellationToken cancellationToken);
}
