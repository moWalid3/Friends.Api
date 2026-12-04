using ErrorOr;
using Friends.Api.DTOs.Auth;

namespace Friends.Api.Services.Contracts;

public interface IAuthService
{
    Task<ErrorOr<UserDto>> RegisterAsync(RegisterMemberUserDto registerDto, string refreshToken);
    Task<ErrorOr<UserDto>> LoginAsync(LoginDto loginDto, string refreshToken);
    Task<ErrorOr<UserDto>> RefreshTokenAsync(string? refreshToken, string newRefreshToken);
    Task<ErrorOr<Success>> LogoutAsync(string userId);
}
