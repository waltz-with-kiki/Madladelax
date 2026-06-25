
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Authentication.Users.Login.Gmail;

namespace Madladelax.DAL.Repositories.Authentication;

internal sealed class GmailLoginDomainRepository : DomainRepository<GmailLogin>, IGmailLoginDomainRepository
{
    public GmailLoginDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
