
namespace Web.Contracts.Auth;

public sealed record class TokenResponse(string AccessToken, string RefreshToken);
