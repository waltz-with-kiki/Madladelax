
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Authentication.PhoneCode;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories.Authentication;

internal sealed class PhoneCodeDomainRepository : DomainRepository<PhoneCode>, IPhoneCodeDomainRepository
{
    public PhoneCodeDomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider) 
        : base(dbContext, timeProvider)
    {
    }
    
    public async Task<PhoneCode?> GetActualByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbSet.Where(x => x.PhoneLoginId == userId &&
        x.IsUsed == false &&
        x.Attempts < 3 &&
        x.ExpiresAt < DateTime.UtcNow &&
        x.DeletedAt == null).FirstOrDefaultAsync(cancellationToken);
    }
}
