
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Betting.BetSessions;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories.Betting;

internal sealed class BetSessionDomainRepository : DomainRepository<BetSession>, IBetSessionDomainRepository
{
    public BetSessionDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }

    public async Task<List<string>> GetExternalIdsByGameAsync(Guid gameId, CancellationToken cancellationToken)
    {
        return await _dbSet.Where(x => x.GameSessionId == gameId && x.ExternalId != null).Select(x => x.ExternalId).ToListAsync(cancellationToken);
    }
}
