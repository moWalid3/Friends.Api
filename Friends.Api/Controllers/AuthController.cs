using Friends.Api.Common;
using Friends.Api.DTOs.Auth;
using Friends.Api.Extensions;
using Friends.Api.Filters;
using Friends.Api.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Friends.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IOptions<JwtSettings> _jwtSettings;

    public AuthController(IAuthService authService, IOptions<JwtSettings> jwtSettings)
    {
        _authService = authService;
        _jwtSettings = jwtSettings;
    }

    [HttpPost("register")]
    [ServiceFilter(typeof(ValidationFilter<RegisterMemberUserDto>))]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Register(RegisterMemberUserDto registerDto)
    {
        var refreshToken = Common.RefreshToken.Generate();

        var result = await _authService.RegisterAsync(registerDto, refreshToken);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendRefreshTokenCookie(refreshToken, _jwtSettings.Value.RefreshTokenExpirationInDays);

        return Ok(result.Value);
    }

    [HttpPost("login")]
    [ServiceFilter(typeof(ValidationFilter<LoginDto>))]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<UserDto>> Login(LoginDto registerDto)
    {
        var refreshToken = Common.RefreshToken.Generate();

        var result = await _authService.LoginAsync(registerDto, refreshToken);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendRefreshTokenCookie(refreshToken, _jwtSettings.Value.RefreshTokenExpirationInDays);

        return Ok(result.Value);
    }

    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> RefreshToken()
    {
        var refreshToken = Request.Cookies[CookieNames.RefreshToken];

        var newRefreshToken = Common.RefreshToken.Generate();

        var result = await _authService.RefreshTokenAsync(refreshToken, newRefreshToken);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendRefreshTokenCookie(newRefreshToken, _jwtSettings.Value.RefreshTokenExpirationInDays);

        return Ok(result.Value);
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Logout()
    {
        var userId = User.GetMemberId();

        await _authService.LogoutAsync(userId);

        Response.Cookies.Delete(CookieNames.RefreshToken);

        return Ok();
    }
}
