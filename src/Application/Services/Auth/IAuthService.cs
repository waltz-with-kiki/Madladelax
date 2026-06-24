
using Madladelax.Domain.Authentication.Users.Login;

namespace Madladelax.Application.Auth.Services;

public interface IAuthService
{
    public (string AccessToken, string RefreshToken) GenerateTokenPairByUser(UserAuth user);
}
