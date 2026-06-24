
namespace Madladelax.Application.Contracts.Auth;

public sealed class PhoneNumberAuthRequest
{
    public string PhoneNumber { get; set; }
    public string Key { get; set; }
}
