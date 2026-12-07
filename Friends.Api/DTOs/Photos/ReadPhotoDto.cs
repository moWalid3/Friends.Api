namespace Friends.Api.DTOs.Photos;

public record ReadPhotoDto
{
    public required string Id { get; init; }
    public required string Url { get; init; }
    public required string PublicId { get; init; }
    public bool IsApproved { get; init; }
}
