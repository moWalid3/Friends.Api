namespace Friends.Api.DTOs.Messages;

public record MessagesReadDto
{
    public required string SenderId { get; init; }
    public required string RecipientId { get; init; }
    public DateTime DateRead { get; init; }
    public int UpdatedCount { get; init; }
}
