
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Catalogs.Tournaments;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories.Catalogs;

internal sealed class TournamentDomainRepository : DomainRepository<Tournament>, ITournamentDomainRepository
{
    public TournamentDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }

    public async Task<Tournament?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        return await _dbSet.Where(x => x.ExternalId == externalId).FirstOrDefaultAsync(cancellationToken);
    }
}
