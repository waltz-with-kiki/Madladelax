
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Catalogs.Skins.Prices;

namespace Madladelax.DAL.Repositories.Catalogs;

internal sealed class PriceDomainRepository : DomainRepository<Price>, IPriceDomainRepository
{
    public PriceDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
