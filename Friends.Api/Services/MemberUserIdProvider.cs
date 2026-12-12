using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace Friends.Api.Services;

public class MemberUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) =>
        connection.User?.FindFirstValue(ClaimTypes.NameIdentifier) ??
        connection.User?.FindFirstValue("sub");
}
