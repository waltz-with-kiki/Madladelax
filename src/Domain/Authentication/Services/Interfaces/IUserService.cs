
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login;
using Madladelax.Domain.Authentication.Users.Login.Phone;

namespace Madladelax.Domain.Authentication.Services.Interfaces;

public interface IUserService
{
    public PhoneLogin CreateUserByNumberAsync(string phoneNumber, CancellationToken cancellationToken);
    public Task<UserAuth> LoginAsync(UserLogin login, CancellationToken cancellationToken);
}
