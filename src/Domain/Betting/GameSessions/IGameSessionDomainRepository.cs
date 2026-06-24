
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Betting.GameSessions;

public interface IGameSessionDomainRepository : IDomainRepository<GameSession>
{
    public Task<GameSession?> FindByExternalIdAsync(int externalId, CancellationToken cancellationToken);
}
