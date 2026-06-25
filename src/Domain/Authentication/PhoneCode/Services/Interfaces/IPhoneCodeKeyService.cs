namespace Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;

public interface IPhoneCodeKeyService
{
    public string GetCurrentKey();
    public List<string> GetAllKeys();
}
