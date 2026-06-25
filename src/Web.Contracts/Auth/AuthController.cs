
using Madladelax.Application.Contracts.Auth;
using Madladelax.Features.Auth.Google;
using Madladelax.Features.Auth.Phone;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Web.Contracts.Auth;

[Route("api/v1/auth")]
public sealed class AuthController : ApiController
{
    [HttpGet("gmail-challenge")]
    public IActionResult GoogleChallenge()
    {
        var properties = new AuthenticationProperties
        {
            RedirectUri = $"{Request.Scheme}://{Request.Host}/api/v1/auth/gmail-signin"
        };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    /// <summary>
    /// Авторизация через gmail
    /// </summary>
    [HttpGet("gmail-signin")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GmailSignInAsync(
        CancellationToken cancellationToken)
    {
        var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        if (!result.Succeeded)
            return Unauthorized();

        var email = result.Principal!.FindFirstValue(ClaimTypes.Email)!;
        var googleId = result.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var tokens =  await Sender.Send(new GmailCallbackCommand(email, googleId), cancellationToken);

        return Ok(new TokenResponse(tokens.AccessToken, tokens.RefreshToken));
    }

    /// <summary>
    /// Попытка входа через телефон (генерация и отправка кода)
    /// </summary>
    [HttpPost("phone-signin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PhoneSignInAsync(
        [FromBody] PhoneNumberLoginRequest request,
        CancellationToken cancellationToken)
    { 
        await Sender.Send(new PhoneNumberLoginCommand(request.PhoneNumber), cancellationToken);

        return Ok();
    }

    /// <summary>
    /// Авторизация через телефон
    /// </summary>
    [HttpPost("phone-auth")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PhoneAuthAsync(
        [FromBody] PhoneNumberAuthRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await Sender.Send(new PhoneNumberAuthCommand(request.PhoneNumber, request.Key), cancellationToken);

        return Ok(new TokenResponse(tokens.AccessToken, tokens.RefreshToken));
    }

    /// <summary>
    /// Проверка аутентификации
    /// </summary>
    [HttpPost("auth-status")]
    [Authorize]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AuthStatusAsync(
        [FromBody] PhoneNumberAuthRequest request,
        CancellationToken cancellationToken)
    {
        return Ok("Пользователь успешно авторизован");
    }
}
