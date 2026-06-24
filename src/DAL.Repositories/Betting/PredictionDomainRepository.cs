
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Betting.Predictions;

namespace Madladelax.DAL.Repositories.Betting;

internal sealed class PredictionDomainRepository : DomainRepository<Prediction>, IPredictionDomainRepository
{
    public PredictionDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
