
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Madladelax.Infrastructure.Hash.Services;

internal sealed class CodeHasher : ICodeHasher
{
    public string Hash(string code, string signingKey)
    {
        var keyBytes = Encoding.UTF8.GetBytes(signingKey);
        var codeBytes = Encoding.UTF8.GetBytes(code);

        using var hmac = new HMACSHA256(keyBytes);
        return Convert.ToHexString(hmac.ComputeHash(codeBytes));
    }

    public bool Verify(string inputCode, string storedHash, string signingKey)
    {
        var inputHash = Hash(inputCode, signingKey);

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(inputHash),
            Encoding.UTF8.GetBytes(storedHash));
    }
}
