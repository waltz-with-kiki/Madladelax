
using Madladelax.Features.Auth.Google;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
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
}
