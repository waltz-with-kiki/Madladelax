
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;
using Madladelax.Domain.Authentication.Services.Interfaces;
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login.Phone;

namespace Madladelax.Domain.Authentication.PhoneCode.Services;

public sealed class PhoneCodeService : IPhoneCodeService
{
    private readonly IPhoneCodeDomainRepository _phoneCodeDomainRepository;
    private readonly ICodeHasher _codeHasher;
    private readonly IPhoneCodeKeyService _phoneCodeKeyService;
    private readonly IUserService _userService;
    public PhoneCodeService(IPhoneCodeDomainRepository phoneCodeDomainRepository,
        ICodeHasher codeHasher,
        IPhoneCodeKeyService phoneCodeKeyService,
        IUserService userService)
    {
        _phoneCodeDomainRepository = phoneCodeDomainRepository;
        _codeHasher = codeHasher;
        _phoneCodeKeyService = phoneCodeKeyService;
        _userService = userService;
    }

    public async Task<string> LoginAsync(Guid phoneLoginId, string hashKey, CancellationToken cancellationToken)
    {
        //TODO: await _phoneCodeDomainRepository.InvalidatePreviousAsync(userId);
        var key = PhoneCode.GenerateKey();
        var hashedCode = _codeHasher.Hash(key, hashKey);

        var phoneCode = PhoneCode.Create(phoneLoginId, key, hashedCode);
        _phoneCodeDomainRepository.Add(phoneCode);

        return phoneCode.RawKey;
    }

    public async Task<bool> VerifyAsync(Guid phoneLoginId, string inputCode, CancellationToken cancellationToken)
    {
        var phoneCode = await _phoneCodeDomainRepository.GetActualByUserIdAsync(phoneLoginId, cancellationToken);
        if (phoneCode is null)
            throw new Exception("Code not found or expired");

        var keys = _phoneCodeKeyService.GetAllKeys();
        bool verifyResult = false;
        foreach(var key in keys)
        {
            verifyResult = _codeHasher.Verify(inputCode, phoneCode.HashedCode, key);
            if (verifyResult)
                break;
        }

        if (verifyResult)
        {
            phoneCode.CodeIsUsed();

            return true;
        }
        else
        {
            if (phoneCode.Attempts >= 3)
            {
                _phoneCodeDomainRepository.DeleteById(phoneCode.Id);
            }
            else
            {
                phoneCode.BadAttempt();
            }

            throw new Exception("Code is not suitable");
        }
    }
}
