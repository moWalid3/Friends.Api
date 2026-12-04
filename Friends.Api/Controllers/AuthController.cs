using Friends.Api.Common;
using Friends.Api.DTOs.Auth;
using Friends.Api.Extensions;
using Friends.Api.Filters;
using Friends.Api.Services.Contracts;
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
        var refreshToken = RefreshToken.Generate();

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
        var refreshToken = RefreshToken.Generate();

        var result = await _authService.LoginAsync(registerDto, refreshToken);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendRefreshTokenCookie(refreshToken, _jwtSettings.Value.RefreshTokenExpirationInDays);

        return Ok(result.Value);
    }
}
