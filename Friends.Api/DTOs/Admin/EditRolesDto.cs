namespace Friends.Api.DTOs.Admin;

public record EditRolesDto
{
    public required List<string> Roles { get; init; }
}
