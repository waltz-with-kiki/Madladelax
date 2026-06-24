
using Madladelax.Application.Services.Publisher;
using Madladelax.Application.Services.Publisher.Messages;
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;
using Madladelax.Domain.Authentication.Services.Interfaces;
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login;
using Mediator;

namespace Madladelax.Features.Auth.Phone;

public sealed class PhoneNumberLoginCommandHandler : ICommandHandler<PhoneNumberLoginCommand>
{
    private readonly ILoginRepository _loginRepository;
    private readonly IUserService _userService;
    private readonly IPhoneCodeService _phoneCodeService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IPhoneCodeKeyService _phoneCodeKeyService;
    public PhoneNumberLoginCommandHandler(ILoginRepository loginRepository,
        IUserService userService,
        IPhoneCodeService phoneCodeService,
        IEventPublisher eventPublisher,
        IPhoneCodeKeyService phoneCodeKeyService)
    {
        _loginRepository = loginRepository;
        _userService = userService;
        _phoneCodeService = phoneCodeService;
        _eventPublisher = eventPublisher;
        _phoneCodeKeyService = phoneCodeKeyService;
    }

    public async ValueTask<Unit> Handle(PhoneNumberLoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _loginRepository.GetByPhoneAsync(command.phoneNumber, cancellationToken);

        if (user == null)
            user = _userService.CreateUserByNumberAsync(command.phoneNumber, cancellationToken);

        var signinKey = _phoneCodeKeyService.GetCurrentKey();

        var key = await _phoneCodeService.LoginAsync(user.Id, signinKey, cancellationToken);

        await _eventPublisher.PublishAsync(
            new PhoneAuthMessage(command.phoneNumber, key),
            cancellationToken);

        return Unit.Value;
    }
}

public record PhoneNumberLoginCommand(string phoneNumber) : ICommand;