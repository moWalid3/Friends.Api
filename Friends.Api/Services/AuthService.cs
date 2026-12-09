using ErrorOr;
using Friends.Api.Common;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Auth;
using Friends.Api.Entities;
using Friends.Api.Errors;
using Friends.Api.Mapping;
using Friends.Api.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Friends.Api.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _dbContext;
    private readonly IOptions<JwtSettings> _jwtSettings;

    public AuthService(
        UserManager<AppUser> userManager,
        AppDbContext dbContext,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _jwtSettings = jwtSettings;
    }

    public async Task<ErrorOr<UserDto>> RegisterAsync(RegisterMemberUserDto registerDto, string refreshToken)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var userRegistrationResult = await RegisterUserAsync(
            registerDto.Email, registerDto.Password, Roles.Member, refreshToken);

        if (userRegistrationResult.IsError)
        {
            return userRegistrationResult.FirstError;
        }

        var user = userRegistrationResult.Value;
        Member member = registerDto.ToMemberEntity(user.Id);

        _dbContext.Members.Add(member);
        await _dbContext.SaveChangesAsync();

        await transaction.CommitAsync();

        var token = GenerateToken(member.Id, user.Email!, Roles.Member);
        return member.ToUserDto(token);
    }

    public async Task<ErrorOr<UserDto>> LoginAsync(LoginDto loginDto, string refreshToken)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);

        if (user is null)
        {
            return AuthErrors.InvalidEmailOrPassword();
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);

        if (!isPasswordValid)
        {
            return AuthErrors.InvalidEmailOrPassword();
        }

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.Value.RefreshTokenExpirationInDays);
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.First();

        var member = await _dbContext.Members
            .FirstOrDefaultAsync(member => member.UserId == user.Id);

        var token = GenerateToken(member.Id, user.Email!, role);
        return member.ToUserDto(token);
    }

    public async Task<ErrorOr<UserDto>> RefreshTokenAsync(string? refreshToken, string newRefreshToken)
    {
        if (refreshToken is null)
        {
            return AuthErrors.FailedRefreshToken();
        }

        var user = await _userManager.Users
            .FirstOrDefaultAsync(user => user.RefreshToken == refreshToken
                && user.RefreshTokenExpiry > DateTime.UtcNow);

        if (user is null)
        {
            return AuthErrors.FailedRefreshToken();
        }

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.Value.RefreshTokenExpirationInDays);
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.First();

        var member = await _dbContext.Members
            .FirstOrDefaultAsync(member => member.UserId == user.Id);

        var token = GenerateToken(member.Id, user.Email!, role);
        return member.ToUserDto(token);
    }

    public async Task<ErrorOr<Success>> LogoutAsync(string userId)
    {
        await _userManager.Users
            .Where(user => user.Id == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(user => user.RefreshToken, _ => null)
                .SetProperty(user => user.RefreshTokenExpiry, _ => null));

        return Result.Success;
    }

    private async Task<ErrorOr<AppUser>> RegisterUserAsync(
       string email, string password, string role, string refreshToken)
    {

        bool emailIsTaken = await _userManager.FindByEmailAsync(email) != null;

        if (emailIsTaken)
        {
            return AuthErrors.ConflictEmailIsTaken(email);
        }

        var user = new AppUser
        {
            Email = email,
            UserName = email,
            RefreshToken = refreshToken,
            RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.Value.RefreshTokenExpirationInDays)
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return AuthErrors.RegistrationFailed(result.Errors.First().Description);
        }

        await _userManager.AddToRoleAsync(user, role);

        return user;
    }

    private string GenerateToken(string memberId, string email, string role)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, memberId),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.Role, role),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Value.Key));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Value.Issuer,
            audience: _jwtSettings.Value.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.Value.ExpirationInMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
