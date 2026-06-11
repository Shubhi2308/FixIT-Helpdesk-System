using FixIt.Api.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FixIt.Api.SignalR;

[Authorize(Policy = AppPolicies.EmployeePolicy)]
public class TicketHub : Hub
{
    private readonly ILogger<TicketHub> _logger;

    public TicketHub(ILogger<TicketHub> logger)
    {
        _logger = logger;
    }

    public async Task JoinTicketGroup(int ticketId)
    {
        var group = HubGroups.TicketGroup(ticketId);
        await Groups.AddToGroupAsync(Context.ConnectionId, group);
        _logger.LogDebug("User {UserId} joined group {Group}", Context.UserIdentifier, group);
    }

    public async Task LeaveTicketGroup(int ticketId)
    {
        var group = HubGroups.TicketGroup(ticketId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
        _logger.LogDebug("User {UserId} left group {Group}", Context.UserIdentifier, group);
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogDebug("Client connected: {ConnectionId}, User: {UserId}", Context.ConnectionId, Context.UserIdentifier);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogDebug("Client disconnected: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
