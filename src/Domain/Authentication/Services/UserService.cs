
using Madladelax.Domain.Authentication.Services.Interfaces;
using Madladelax.Domain.Authentication.Users;
using System.Text.RegularExpressions;

namespace Madladelax.Domain.Authentication.Services;

public sealed partial class UserService : IUserService
{
    private readonly IUserDomainRepository _userDomainRepository;

    public UserService(IUserDomainRepository userDomainRepository)
    {
        _userDomainRepository = userDomainRepository;
    }

    public async Task<User> LoginAsync(string? phoneNumber, string? email, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber) && string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("Phone number or email is required.");

        if (!string.IsNullOrWhiteSpace(phoneNumber) && !PhoneRegex().IsMatch(phoneNumber))
            throw new InvalidOperationException("Invalid phone number format.");

        if (!string.IsNullOrWhiteSpace(email) && !EmailRegex().IsMatch(email))
            throw new InvalidOperationException("Invalid email format.");

        var user = phoneNumber is not null
            ? await _userDomainRepository.GetByPhoneAsync(phoneNumber, cancellationToken)
            : await _userDomainRepository.FindByEmailAsync(email!, cancellationToken);

        if (user is not null)
            return user;

        var newUser = User.PhoneRegister(phoneNumber);
        _userDomainRepository.Add(newUser);

        return newUser;
    }

    [GeneratedRegex(@"^\+[1-9]\d{7,14}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
