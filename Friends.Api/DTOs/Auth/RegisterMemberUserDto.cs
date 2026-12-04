using Friends.Api.Entities.Enums;

namespace Friends.Api.DTOs.Auth;

public record RegisterMemberUserDto
{
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required string Password { get; init; }
    public required string City { get; init; }
    public required string Country { get; init; }
    public string? Description { get; init; }
    public required Gender Gender { get; init; }
    public DateOnly DateOfBirth { get; init; }
}
