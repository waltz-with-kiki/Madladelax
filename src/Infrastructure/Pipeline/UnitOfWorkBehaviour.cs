using Madladelax.Application.Services;
using Mediator;
using System;


namespace Madladelax.Infrastructure.Pipeline;
/// <summary>
/// 
/// </summary>
internal sealed class UnitOfWorkBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest: IMessage
{
    private readonly IDbUnitOfWork _dbUnitOfWork;

    public UnitOfWorkBehaviour(IDbUnitOfWork dbUnitOfWork)
    {
        _dbUnitOfWork = dbUnitOfWork;
    }

    public async ValueTask<TResponse> Handle(TRequest message, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
    {
        if (IsWriteOperation() is false)
        {
            return await next(message, cancellationToken);
        }

        var response = await next(message, cancellationToken);

        await _dbUnitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }

    private static bool IsWriteOperation() => typeof(TRequest).Name.EndsWith("Command")
                                          || typeof(TRequest).Name.EndsWith("Handler");
}
