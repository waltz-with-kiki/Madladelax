
using Madladelax.Common.Utils;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Madladelax.Infrastructure.Auth;

internal sealed class IdentityProvider : IIdentityProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IdentityProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? GetRoleId() => GetClaimGuidValue(ClaimTypes.Role);

    public Guid? GetUserId() => GetClaimGuidValue(ClaimTypes.NameIdentifier);

    private string? GetClaimValue(string claimType)
    {
        var claimValue = _httpContextAccessor.HttpContext?.User.Claims
            .FirstOrDefault(c => c.Type == claimType)?.Value;

        return claimType;
    }

    private Guid? GetClaimGuidValue(string claimType)
    {
        var value = GetClaimValue(claimType);

        if (Guid.TryParse(value, out var result))
            return result;

        return null;
    }
}
