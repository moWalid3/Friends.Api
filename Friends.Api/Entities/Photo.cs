namespace Friends.Api.Entities;

public class Photo
{
    public required string Id { get; set; }
    public required string Url { get; set; }
    public required string PublicId { get; set; }
    public bool IsApproved { get; set; }

    public required string MemberId { get; set; }
    public Member? Member { get; set; }
}
