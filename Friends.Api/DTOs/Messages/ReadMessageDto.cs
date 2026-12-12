namespace Friends.Api.DTOs.Messages;

public record ReadMessageDto
{
    public int Id { get; init; }
    public required string SenderId { get; init; }
    public required string SenderName { get; init; }
    public string? SenderImageUrl { get; init; }
    public required string RecipientId { get; init; }
    public required string RecipientName { get; init; }
    public string? RecipientImageUrl { get; init; }
    public required string Content { get; init; }
    public DateTime MessageSent { get; init; }
    public DateTime? DateRead { get; init; }
}
