
using Madladelax.Domain.Authentication.Enums;

namespace Madladelax.Domain.Authentication.Users.Login;

public sealed class UserAuth
{
    public Guid Id { get; set; }
    public string? Nick { get; set; }
    public Role Role { get; set; }
    public Guid? GmailLoginId { get; set; }
    public Guid? PhoneLoginId { get; set; }
    public string AuthCode { get; set; }

    public Guid GetActiveLoginId() =>
        GmailLoginId ?? PhoneLoginId ?? throw new InvalidOperationException("No login attached");
}
