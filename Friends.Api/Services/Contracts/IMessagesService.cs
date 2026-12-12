using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DTOs.Messages;
using Friends.Api.RequestParameters;

namespace Friends.Api.Services.Contracts;

public interface IMessagesService
{
    Task<ErrorOr<List<ReadConversationDto>>> GetConversationsAsync(string memberId);
    Task<ErrorOr<PagedResult<ReadMessageDto>>> GetConversationAsync(
        string memberId,
        string otherMemberId,
        PaginationParameters pagination);
    Task<ErrorOr<ReadMessageDto>> SendAsync(string senderId, SendMessageDto sendMessageDto);
    Task<ErrorOr<MessagesReadDto>> MarkAsReadAsync(string recipientId, string senderId);
}
