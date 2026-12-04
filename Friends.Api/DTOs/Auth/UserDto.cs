namespace Friends.Api.DTOs.Auth;

public record UserDto
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? ImageUrl { get; init; }
    public required string Token { get; init; }
}
