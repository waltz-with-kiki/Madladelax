
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Web.Contracts;

/// <summary>
/// Базовый контроллер для API
/// </summary>
[ApiController]
public abstract class ApiController : ControllerBase
{
    private ISender? _sender;

    /// <summary>
    /// Отправитель команд и запросов для работы с обработчика команд и запросов
    /// </summary>
    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetRequiredService<IMediator>();
}
