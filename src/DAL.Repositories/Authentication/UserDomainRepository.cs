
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

    public async Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }
    public async Task<User?> GetByPhoneAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber, cancellationToken);
    }
}
