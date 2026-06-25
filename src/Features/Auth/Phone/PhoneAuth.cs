using Madladelax.Application.Auth.Services;
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;
using Madladelax.Domain.Authentication.Services.Interfaces;
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login;
using Mediator;

namespace Madladelax.Features.Auth.Phone;

public sealed class PhoneNumberAuthCommandHandler : ICommandHandler<PhoneNumberAuthCommand, (string AccessToken, string RefreshToken)>
{
    private readonly ILoginRepository _loginRepository;
    private readonly IUserService _userService;
    private readonly IPhoneCodeService _phoneCodeService;
    private readonly IAuthService _authService;

    public PhoneNumberAuthCommandHandler(ILoginRepository loginRepository,
        IUserService userService,
        IPhoneCodeService phoneCodeService,
        IAuthService authService)
    {
        _loginRepository = loginRepository;
        _userService = userService;
        _phoneCodeService = phoneCodeService;
        _authService = authService;
    }

    public async ValueTask<(string AccessToken, string RefreshToken)> Handle(PhoneNumberAuthCommand command, CancellationToken cancellationToken)
    {
        var phoneLogin = await _loginRepository.GetByPhoneAsync(command.PhoneNumber, cancellationToken);
        if (phoneLogin == null)
            throw new Exception("Пользователь с таким номером отсутствует");

        var isVerified = await _phoneCodeService.VerifyAsync(phoneLogin.Id, command.Key, cancellationToken);
        if (!isVerified)
            throw new Exception("Неверный код, попробуйте еще раз");

        var userAuth = await _userService.LoginAsync(phoneLogin, cancellationToken);

        var tokens = _authService.GenerateTokenPairByUser(userAuth);
        return tokens;
    }
}

public record PhoneNumberAuthCommand(string PhoneNumber, string Key) : ICommand<(string AccessToken, string RefreshToken)>;