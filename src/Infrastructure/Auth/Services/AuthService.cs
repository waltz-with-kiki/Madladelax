using Madladelax.Application.Auth.Services;
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Madladelax.Host.Infrastructure.Services;

public sealed class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;
    private readonly IUserDomainRepository _userDomainRepository;
    public AuthService(IConfiguration configuration,
        IMemoryCache cache,
        IUserDomainRepository userDomainRepository)
    {
        _configuration = configuration;
        _cache = cache;
        _userDomainRepository = userDomainRepository;
    }

    /*public async Task<(string AccessToken, string RefreshToken)> GmailLoginAsync(string email, 
        string googleId, CancellationToken cancellationToken)
    {
        var user = await _userDomainRepository.FindByEmailAsync(email, cancellationToken);

        if (user is null)
        {
            user = User.GmailRegister(email);
            _userDomainRepository.Add(user);
        }

        return GenerateTokenPair(user);
    }*/

    public (string AccessToken, string RefreshToken) GenerateTokenPairByUser(UserAuth user)
    {
        return (
            GenerateJwtAccessToken(user),
            GenerateRefreshToken(user)
            );
    }

    private string GenerateJwtAccessToken(UserAuth user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new ArgumentException());
        var tokenDescriptor = new SecurityTokenDescriptor
        {

            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.NameIdentifier, user.AuthCode),
                new Claim(ClaimTypes.Role, user.Role.Value.ToString()),
                new Claim("role_name", user.Role.Name.ToString()),
                new Claim("token_type", "access")
            ]),
            Issuer = _configuration["Jwt:Issuer"],
            Expires = DateTime.UtcNow.AddHours(24),
            SigningCredentials =
                new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private string GenerateRefreshToken(UserAuth user)
    {
        var jti = Guid.NewGuid().ToString();

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new ArgumentException());
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
            new Claim(JwtRegisteredClaimNames.Jti, jti),
                new Claim("auth", user.AuthCode),
                new Claim("role_id", user.Role.Value.ToString()),
                new Claim("token_type", "refresh")
            ]),
            Issuer = _configuration["Jwt:Issuer"],
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials =
                new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        var refreshToken = tokenHandler.WriteToken(token);

        _cache.Set(refreshToken, new RefreshTokenData
        {
            UserId = user.Id.ToString(),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            Jti = jti
        }, TimeSpan.FromDays(7));

        return refreshToken;
    }

    private class RefreshTokenData
    {
        public string UserId { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public string? Jti { get; set; }
    }
}
