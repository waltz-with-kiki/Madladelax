
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Authentication.Users;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories.Authentication;

internal sealed class UserDomainRepository : DomainRepository<User>, IUserDomainRepository
{
    public UserDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
}
