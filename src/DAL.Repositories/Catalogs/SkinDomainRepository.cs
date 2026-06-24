
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Catalogs.Skins;

namespace Madladelax.DAL.Repositories.Catalogs;

internal sealed class SkinDomainRepository : DomainRepository<Skin>, ISkinDomainRepository
{
    public SkinDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
