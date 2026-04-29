
using Mediator;

namespace Madladelax.Features.Auth;

public sealed class PhoneLoginCommandHandler : ICommandHandler<PhoneLoginCommand>
{
    public ValueTask<Unit> Handle(PhoneLoginCommand command, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public record PhoneLoginCommand(string PhoneNumber) : ICommand;