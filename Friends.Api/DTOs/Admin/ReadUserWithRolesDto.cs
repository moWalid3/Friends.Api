namespace Friends.Api.DTOs.Admin;

public record ReadUserWithRolesDto
{
    public required string Id { get; init; }
    public required string Email { get; init; }
    public required IReadOnlyList<string> Roles { get; init; }
}
