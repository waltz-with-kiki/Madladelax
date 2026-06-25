
using Domain.Primitives.EntityTemplates;
using Madladelax.Domain.Authentication.Enums;
using Madladelax.Domain.Authentication.Users.Login.Gmail;
using Madladelax.Domain.Authentication.Users.Login.Phone;

namespace Madladelax.Domain.Authentication.Users;

public sealed partial class User : DomainAuditableEntity
{
    public string? Nick { get; private set; }
    public Role Role { get; private set; }
    private User() { }
    public static User Create(string? nick = null)
    {
        return new User
        {
            Nick = nick,
            Role = Role.Base
        };
    }

    public static PhoneLogin RegisterByPhone(string phoneNumber)
    {
        var login = PhoneLogin.Register(phoneNumber);
        return login;
    }

    public static GmailLogin RegisterByGmail(string email, string? googleSub = null)
    {
        var login = GmailLogin.Register(email, googleSub);
        return login;
    }
}
