namespace Friends.Api.DTOs.Messages;

public record ReadConversationDto
{
    public required string MemberId { get; init; }
    public required string MemberName { get; init; }
    public string? MemberImageUrl { get; init; }
    public required ReadMessageDto LastMessage { get; init; }
    public int UnreadCount { get; init; }
}
