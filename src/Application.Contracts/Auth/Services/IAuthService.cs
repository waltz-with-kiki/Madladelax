
namespace Madladelax.Application.Contracts.Auth.Services;

public interface IAuthService
{
    public Task<(string AccessToken, string RefreshToken)> GmailLoginAsync(string email,
        string googleId, CancellationToken ct);
}
