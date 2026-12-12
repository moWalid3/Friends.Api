using Friends.Api.Extensions;
using Friends.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Friends.Api.Hubs;

[Authorize]
public class PresenceHub : Hub
{
    private readonly PresenceTracker _presenceTracker;

    public PresenceHub(PresenceTracker presenceTracker)
    {
        _presenceTracker = presenceTracker;
    }

    public override async Task OnConnectedAsync()
    {
        var memberId = Context.User!.GetMemberId();
        var cameOnline = _presenceTracker.AddConnection(memberId, Context.ConnectionId);

        await Clients.Caller.SendAsync("OnlineMembers", _presenceTracker.GetOnlineMembers());
        if (cameOnline)
        {
            await Clients.Others.SendAsync("UserIsOnline", memberId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var memberId = Context.User!.GetMemberId();
        var wentOffline = _presenceTracker.RemoveConnection(memberId, Context.ConnectionId);

        if (wentOffline)
        {
            await Clients.Others.SendAsync("UserIsOffline", memberId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public Task<IReadOnlyList<string>> GetOnlineMembers() =>
        Task.FromResult(_presenceTracker.GetOnlineMembers());
}
