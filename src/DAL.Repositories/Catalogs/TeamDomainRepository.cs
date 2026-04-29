
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Catalogs.Teams;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories.Catalogs;

internal sealed class TeamDomainRepository : DomainRepository<Team>, ITeamDomainRepository
{
    public TeamDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }

    public async Task<Team?> FindByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        return await _dbSet.Where(x => x.ExternalId == externalId).FirstOrDefaultAsync(cancellationToken);
    }
}
