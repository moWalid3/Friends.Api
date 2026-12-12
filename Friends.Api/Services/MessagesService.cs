using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Messages;
using Friends.Api.Entities;
using Friends.Api.Errors;
using Friends.Api.Mapping;
using Friends.Api.RequestParameters;
using Friends.Api.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Friends.Api.Services;

public class MessagesService : IMessagesService
{
    private readonly AppDbContext _dbContext;

    public MessagesService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ErrorOr<List<ReadConversationDto>>> GetConversationsAsync(string memberId)
    {
        var participantMessages = _dbContext.Messages
            .AsNoTracking()
            .Where(message => message.SenderId == memberId || message.RecipientId == memberId);

        var latestMessages = await participantMessages
            .Where(message => !_dbContext.Messages.Any(otherMessage =>
                ((otherMessage.SenderId == message.SenderId &&
                  otherMessage.RecipientId == message.RecipientId) ||
                 (otherMessage.SenderId == message.RecipientId &&
                  otherMessage.RecipientId == message.SenderId)) &&
                (otherMessage.MessageSent > message.MessageSent ||
                 (otherMessage.MessageSent == message.MessageSent && otherMessage.Id > message.Id))))
            .Select(MessageMappings.ToReadDtoProjection())
            .ToListAsync();

        var unreadCounts = await _dbContext.Messages
            .AsNoTracking()
            .Where(message => message.RecipientId == memberId && message.DateRead == null)
            .GroupBy(message => message.SenderId)
            .Select(group => new { MemberId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.MemberId, group => group.Count);

        var conversations = latestMessages
            .Select(message =>
            {
                var isCurrentMemberSender = message.SenderId == memberId;

                return new ReadConversationDto
                {
                    MemberId = isCurrentMemberSender ? message.RecipientId : message.SenderId,
                    MemberName = isCurrentMemberSender ? message.RecipientName : message.SenderName,
                    MemberImageUrl = isCurrentMemberSender ? message.RecipientImageUrl : message.SenderImageUrl,
                    LastMessage = message,
                    UnreadCount = unreadCounts.GetValueOrDefault(
                        isCurrentMemberSender ? message.RecipientId : message.SenderId)
                };
            })
            .OrderByDescending(conversation => conversation.LastMessage.MessageSent)
            .ThenByDescending(conversation => conversation.LastMessage.Id)
            .ToList();

        return conversations;
    }

    public async Task<ErrorOr<PagedResult<ReadMessageDto>>> GetConversationAsync(
        string memberId,
        string otherMemberId,
        PaginationParameters pagination)
    {
        if (memberId == otherMemberId)
        {
            return MessageErrors.ValidationCannotMessageYourself();
        }

        if (!await _dbContext.Members.AnyAsync(member => member.Id == memberId))
        {
            return MessageErrors.NotFoundMember(memberId);
        }

        if (!await _dbContext.Members.AnyAsync(member => member.Id == otherMemberId))
        {
            return MessageErrors.NotFoundMember(otherMemberId);
        }

        var query = _dbContext.Messages
            .AsNoTracking()
            .Where(message =>
                (message.SenderId == memberId && message.RecipientId == otherMemberId) ||
                (message.SenderId == otherMemberId && message.RecipientId == memberId));

        var totalCount = await query.CountAsync();
        var messages = await query
            .OrderByDescending(message => message.MessageSent)
            .ThenByDescending(message => message.Id)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(MessageMappings.ToReadDtoProjection())
            .ToListAsync();

        messages.Reverse();
        return new PagedResult<ReadMessageDto>(messages, totalCount, pagination);
    }

    public async Task<ErrorOr<ReadMessageDto>> SendAsync(string senderId, SendMessageDto sendMessageDto)
    {
        if (senderId == sendMessageDto.RecipientId)
        {
            return MessageErrors.ValidationCannotMessageYourself();
        }

        var members = await _dbContext.Members
            .Where(member => member.Id == senderId || member.Id == sendMessageDto.RecipientId)
            .ToDictionaryAsync(member => member.Id);

        if (!members.ContainsKey(senderId))
        {
            return MessageErrors.NotFoundMember(senderId);
        }

        if (!members.ContainsKey(sendMessageDto.RecipientId))
        {
            return MessageErrors.NotFoundMember(sendMessageDto.RecipientId);
        }

        var content = sendMessageDto.Content.Trim();

        var message = new Message
        {
            SenderId = senderId,
            RecipientId = sendMessageDto.RecipientId,
            Content = content,
            MessageSent = DateTime.UtcNow
        };

        _dbContext.Messages.Add(message);
        await _dbContext.SaveChangesAsync();

        var sender = members[senderId];
        var recipient = members[sendMessageDto.RecipientId];
        return message.ToReadDto(sender, recipient);
    }

    public async Task<ErrorOr<MessagesReadDto>> MarkAsReadAsync(string recipientId, string senderId)
    {
        if (recipientId == senderId)
        {
            return MessageErrors.ValidationCannotMessageYourself();
        }

        if (!await _dbContext.Members.AnyAsync(member => member.Id == recipientId))
        {
            return MessageErrors.NotFoundMember(recipientId);
        }

        if (!await _dbContext.Members.AnyAsync(member => member.Id == senderId))
        {
            return MessageErrors.NotFoundMember(senderId);
        }

        var dateRead = DateTime.UtcNow;
        var updatedCount = await _dbContext.Messages
            .Where(message =>
                message.SenderId == senderId &&
                message.RecipientId == recipientId &&
                message.DateRead == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(message => message.DateRead, dateRead));

        return new MessagesReadDto
        {
            SenderId = senderId,
            RecipientId = recipientId,
            DateRead = dateRead,
            UpdatedCount = updatedCount
        };
    }

}
