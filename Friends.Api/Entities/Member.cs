using Friends.Api.Entities.Enums;

namespace Friends.Api.Entities;

public class Member
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public required Gender Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime LastActive { get; set; } = DateTime.UtcNow;

    public required string UserId { get; set; }
    public AppUser? User { get; set; }

    public ICollection<MemberLike> LikedMembers { get; set; } = [];
    public ICollection<MemberLike> LikedByMembers { get; set; } = [];

    public ICollection<Photo> Photos { get; set; } = [];
}
