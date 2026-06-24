
using Madladelax.Domain.Authentication.Users.Login.Gmail;
using Madladelax.Domain.Authentication.Users.Login.Phone;

namespace Madladelax.Domain.Authentication.Users.Login;

public interface ILoginRepository
{
    public Task<PhoneLogin?> GetByPhoneAsync(string phoneNumber, CancellationToken cancellationToken);
    public Task<GmailLogin?> FindByEmailAsync(string email, CancellationToken cancellationToken);
    public Task<UserAuth> GetUserAuthByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
