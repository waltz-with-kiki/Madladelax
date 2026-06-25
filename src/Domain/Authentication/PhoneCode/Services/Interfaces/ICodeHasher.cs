
namespace Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;

public interface ICodeHasher
{
    string Hash(string code, string signingKey);
    bool Verify(string inputCode, string storedHash, string signingKey);
}
