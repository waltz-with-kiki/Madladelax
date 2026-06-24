
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Betting.MemberPrediction;

namespace Madladelax.DAL.Repositories.Betting;

internal sealed class MemberPredictionDomain : DomainRepository<MemberPrediction>, IMemberPredictionDomainRepository
{
    public MemberPredictionDomain(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
