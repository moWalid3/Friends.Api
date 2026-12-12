using Friends.Api.DTOs.Messages;
using Friends.Api.Entities;
using System.Linq.Expressions;

namespace Friends.Api.Mapping;

public static class MessageMappings
{
    public static ReadMessageDto ToReadDto(this Message message, Member sender, Member recipient)
    {
        return new ReadMessageDto
        {
            Id = message.Id,
            SenderId = sender.Id,
            SenderName = sender.Name,
            SenderImageUrl = sender.ImageUrl,
            RecipientId = recipient.Id,
            RecipientName = recipient.Name,
            RecipientImageUrl = recipient.ImageUrl,
            Content = message.Content,
            MessageSent = message.MessageSent,
            DateRead = message.DateRead
        };
    }

    public static Expression<Func<Message, ReadMessageDto>> ToReadDtoProjection()
    {
        return message => new ReadMessageDto
        {
            Id = message.Id,
            SenderId = message.SenderId,
            SenderName = message.Sender!.Name,
            SenderImageUrl = message.Sender.ImageUrl,
            RecipientId = message.RecipientId,
            RecipientName = message.Recipient!.Name,
            RecipientImageUrl = message.Recipient.ImageUrl,
            Content = message.Content,
            MessageSent = message.MessageSent,
            DateRead = message.DateRead
        };
    }
}
