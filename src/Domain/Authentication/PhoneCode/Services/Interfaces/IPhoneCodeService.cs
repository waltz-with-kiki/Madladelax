namespace Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;

public interface IPhoneCodeService
{
    public Task<string> LoginAsync(Guid phoneLoginId, string hashKey, CancellationToken cancellationToken);
    public Task<bool> VerifyAsync(Guid phoneLoginId, string inputCode, CancellationToken cancellationToken);
}
