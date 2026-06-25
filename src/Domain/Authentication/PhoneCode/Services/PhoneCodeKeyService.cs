
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;

namespace Madladelax.Domain.Authentication.PhoneCode.Services;

public sealed class PhoneCodeKeyService : IPhoneCodeKeyService
{
    public string GetCurrentKey()
    {
        return "As8Dl0P-1";
    }

    public List<string> GetAllKeys()
    {
        return new List<string> { "As8Dl0P-1", "sdwqd" };
    }
}
