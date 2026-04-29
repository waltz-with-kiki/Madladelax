
using Madladelax.Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Authentication.Users;

public interface IUserDomainRepository : IDomainRepository<User>
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken);
    public Task<User?> GetByPhoneAsync(string phoneNumber, CancellationToken cancellationToken);
}
