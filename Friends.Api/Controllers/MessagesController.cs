using Friends.Api.DTOs.Messages;
using Friends.Api.Extensions;
using Friends.Api.Filters;
using Friends.Api.Hubs;
using Friends.Api.RequestParameters;
using Friends.Api.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Friends.Api.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessagesService _messagesService;
    private readonly IHubContext<ChatHub> _chatHub;

    public MessagesController(IMessagesService messagesService, IHubContext<ChatHub> chatHub)
    {
        _messagesService = messagesService;
        _chatHub = chatHub;
    }

    [HttpGet("conversations")]
    [ProducesResponseType(typeof(List<ReadConversationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ReadConversationDto>>> GetConversations()
    {
        var result = await _messagesService.GetConversationsAsync(User.GetMemberId());
        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }

    [HttpGet("{otherMemberId}")]
    [ProducesResponseType(typeof(List<ReadMessageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ReadMessageDto>>> GetConversation(
        string otherMemberId,
        [FromQuery] PaginationParameters pagination)
    {
        var result = await _messagesService.GetConversationAsync(
            User.GetMemberId(), otherMemberId, pagination);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendPaginationHeaders(result.Value);
        return Ok(result.Value.Items);
    }

    [HttpPost]
    [ServiceFilter(typeof(ValidationFilter<SendMessageDto>))]
    [ProducesResponseType(typeof(ReadMessageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReadMessageDto>> Send(SendMessageDto sendMessageDto)
    {
        var result = await _messagesService.SendAsync(User.GetMemberId(), sendMessageDto);
        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        await BroadcastMessageAsync(result.Value);
        return Ok(result.Value);
    }

    [HttpPost("{otherMemberId}/read")]
    [ProducesResponseType(typeof(MessagesReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MessagesReadDto>> MarkAsRead(string otherMemberId)
    {
        var result = await _messagesService.MarkAsReadAsync(User.GetMemberId(), otherMemberId);
        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        await _chatHub.Clients.User(otherMemberId).SendAsync("MessagesRead", result.Value);
        return Ok(result.Value);
    }

    private async Task BroadcastMessageAsync(ReadMessageDto message)
    {
        await Task.WhenAll(
            _chatHub.Clients.User(message.SenderId).SendAsync("ReceiveMessage", message),
            _chatHub.Clients.User(message.RecipientId).SendAsync("ReceiveMessage", message));
    }
}
