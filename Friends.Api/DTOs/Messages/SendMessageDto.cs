namespace Friends.Api.DTOs.Messages;

public record SendMessageDto
{
    public required string RecipientId { get; init; }
    public required string Content { get; init; }
}
