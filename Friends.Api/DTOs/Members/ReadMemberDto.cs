namespace Friends.Api.DTOs.Members;

public record ReadMemberDto
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? ImageUrl { get; init; }
    public required string City { get; init; }
    public required DateOnly DateOfBirth { get; init; }
    public required bool IsLiked { get; init; }
}
