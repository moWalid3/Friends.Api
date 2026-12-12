using Friends.Api.Entities.Enums;

namespace Friends.Api.DTOs.Members;

public record UpdateMemberDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string City { get; init; }
    public required string Country { get; init; }
    public required Gender Gender { get; init; }
    public DateOnly DateOfBirth { get; init; }
}
