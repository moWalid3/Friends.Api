using Friends.Api.DTOs.Messages;
using Friends.Api.Extensions;
using Friends.Api.Services.Contracts;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Friends.Api.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMessagesService _messagesService;
    private readonly IValidator<SendMessageDto> _sendMessageValidator;

    public ChatHub(
        IMessagesService messagesService,
        IValidator<SendMessageDto> sendMessageValidator)
    {
        _messagesService = messagesService;
        _sendMessageValidator = sendMessageValidator;
    }

    public async Task<ReadMessageDto> SendMessage(SendMessageDto sendMessageDto)
    {
        var validationResult = await _sendMessageValidator.ValidateAsync(
            sendMessageDto,
            Context.ConnectionAborted);
        if (!validationResult.IsValid)
        {
            throw new HubException(string.Join(" ", validationResult.Errors.Select(error => error.ErrorMessage)));
        }

        var result = await _messagesService.SendAsync(Context.User!.GetMemberId(), sendMessageDto);
        if (result.IsError)
        {
            throw new HubException(result.FirstError.Description);
        }

        var message = result.Value;
        await Task.WhenAll(
            Clients.User(message.SenderId).SendAsync("ReceiveMessage", message),
            Clients.User(message.RecipientId).SendAsync("ReceiveMessage", message));

        return message;
    }

    public async Task<MessagesReadDto> MarkAsRead(string senderId)
    {
        var result = await _messagesService.MarkAsReadAsync(Context.User!.GetMemberId(), senderId);
        if (result.IsError)
        {
            throw new HubException(result.FirstError.Description);
        }

        await Clients.User(senderId).SendAsync("MessagesRead", result.Value);
        return result.Value;
    }
}
