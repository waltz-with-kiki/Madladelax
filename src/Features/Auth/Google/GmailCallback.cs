using Madladelax.Application.Auth.Services;
using Mediator;

namespace Madladelax.Features.Auth.Google;

public sealed class GmailCallbackCommandHandler : ICommandHandler<GmailCallbackCommand,
    (string AccessToken, string RefreshToken)>
{
    private readonly IAuthService _authService;

    public GmailCallbackCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async ValueTask<(string AccessToken, string RefreshToken)> Handle(GmailCallbackCommand command, CancellationToken cancellationToken)
    {
        //return await _authService.GenerateTokenPairByUser(command.Gmail, command.GoogleId, cancellationToken);
        return ("", "");
    }
}

public record GmailCallbackCommand(string Gmail, string GoogleId) : ICommand<(string AccessToken, string RefreshToken)>;