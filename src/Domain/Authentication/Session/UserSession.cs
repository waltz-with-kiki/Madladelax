
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Authentication.Session;

public sealed class UserSession : DomainAuditableEntity
{
    public Guid UserId { get; private set; }
    public string RefreshToken { get; private set; }
    public string IpAddress { get; private set; }
    public string UserAgent { get; private set; }
    public string? DeviceId { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
}
