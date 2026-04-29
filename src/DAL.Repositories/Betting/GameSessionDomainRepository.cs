
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Betting.GameSessions;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories.Betting;

internal sealed class GameSessionDomainRepository : DomainRepository<GameSession>, IGameSessionDomainRepository
{
    public GameSessionDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }

    public async Task<GameSession?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        return await _dbSet.Where(x => x.ExternalId == externalId).FirstOrDefaultAsync(cancellationToken);
    }
}
