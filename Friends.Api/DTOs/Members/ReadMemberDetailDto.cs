using Friends.Api.Entities.Enums;

namespace Friends.Api.DTOs.Members;

public record ReadMemberDetailDto
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? ImageUrl { get; init; }
    public required string City { get; init; }
    public required string Country { get; init; }
    public required DateOnly DateOfBirth { get; init; }
    public string? Description { get; init; }
    public required Gender Gender { get; init; }
    public DateTime Created { get; init; }
    public DateTime LastActive { get; init; }
    public required bool IsLiked { get; init; }
}
