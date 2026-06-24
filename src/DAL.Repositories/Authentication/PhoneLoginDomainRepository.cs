

using Madladelax.DAL.Postgres;
using Madladelax.Domain.Authentication.Users.Login.Phone;

namespace Madladelax.DAL.Repositories.Authentication;

internal sealed class PhoneLoginDomainRepository : DomainRepository<PhoneLogin>, IPhoneLoginDomainRepository
{
    public PhoneLoginDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
