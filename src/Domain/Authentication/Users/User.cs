
using Domain.Primitives.EntityTemplates;
using Madladelax.Domain.Authentication.Enums;


namespace Madladelax.Domain.Authentication.Users;

public sealed partial class User : DomainAuditableEntity
{
    public string? PhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public Role Role { get; private set; }
    public bool IsPhoneVerified { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public string AuthCode() => PhoneNumber is not null ? PhoneNumber
        : Email!;

    private User(string? phoneNumber = null, string? email = null, bool isPhoneVerified = false, bool isEmailVerified = false)
    {
        PhoneNumber = phoneNumber;
        Email = email;
        Role = Role.Base;
        IsPhoneVerified = isPhoneVerified;
        IsEmailVerified = isEmailVerified;
    }

    public static User GmailRegister(string gmail)
    {
        return new User(
            email: gmail,
            isEmailVerified: true);
    }

    public static User PhoneRegister(string phoneNumber)
    {
        return new User(
            phoneNumber: phoneNumber,
            isPhoneVerified: true);
    }
}
