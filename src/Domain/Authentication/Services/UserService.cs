
using Madladelax.Domain.Authentication.Services.Interfaces;
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login;
using Madladelax.Domain.Authentication.Users.Login.Gmail;
using Madladelax.Domain.Authentication.Users.Login.Phone;
using System.Text.RegularExpressions;

namespace Madladelax.Domain.Authentication.Services;

public sealed partial class UserService : IUserService
{
    private readonly IUserDomainRepository _userDomainRepository;
    private readonly ILoginRepository _loginRepository;
    private readonly IPhoneLoginDomainRepository _userLoginDomainRepository;
    private readonly IGmailLoginDomainRepository _gmailLoginDomainRepository;

    public UserService(IUserDomainRepository userDomainRepository,
        ILoginRepository loginRepository,
        IPhoneLoginDomainRepository userLoginDomainRepository,
        IGmailLoginDomainRepository gmailLoginDomainRepository)
    {
        _userDomainRepository = userDomainRepository;
        _loginRepository = loginRepository;
        _userLoginDomainRepository = userLoginDomainRepository;
        _gmailLoginDomainRepository = gmailLoginDomainRepository;
    }

    public PhoneLogin CreateUserByNumberAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new InvalidOperationException("Phone number or email is required.");

        if (!string.IsNullOrWhiteSpace(phoneNumber) && !PhoneRegex().IsMatch(phoneNumber))
            throw new InvalidOperationException("Invalid phone number format.");

        var phoneLogin = User.RegisterByPhone(phoneNumber);

        _userLoginDomainRepository.Add(phoneLogin);

        return phoneLogin;
    }

    public async Task<UserAuth> LoginAsync(UserLogin login, CancellationToken cancellationToken)
    {
        if(login.IsPendingUser)
        {
            var user = User.Create();
            await _userDomainRepository.AddAsync(user, cancellationToken);
            login.AttachUser(user.Id);
        }

        return await _loginRepository.GetUserAuthByUserIdAsync(login.UserId!.Value, cancellationToken);
    }

    [GeneratedRegex(@"^\+[1-9]\d{7,14}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
