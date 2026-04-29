
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Betting.BetSituations;

namespace Madladelax.DAL.Repositories.Betting;

internal sealed class BetSituationDomainRepository : DomainRepository<BetSituation>
{
    public BetSituationDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
