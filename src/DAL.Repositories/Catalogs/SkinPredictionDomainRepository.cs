
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Betting.Predictions.SkinPredictions;

namespace Madladelax.DAL.Repositories.Catalogs;

internal sealed class SkinPredictionDomainRepository : DomainRepository<SkinPrediction>, ISkinPredictionDomainRepository
{
    public SkinPredictionDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
