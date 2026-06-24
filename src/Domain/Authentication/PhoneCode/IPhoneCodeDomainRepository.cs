
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Authentication.PhoneCode;

public interface IPhoneCodeDomainRepository : IDomainRepository<PhoneCode>
{
    public Task<PhoneCode?> GetActualByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
