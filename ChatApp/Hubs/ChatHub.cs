using System.Security.Claims;
using ChatApp.Data;
using ChatApp.Models;
using ChatApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Hubs;

[Authorize] // <— vacib
public class ChatHub(AppDbContext db, PresenceTracker presence) : Hub
{
    private static string GroupFor(string userId) => $"user:{userId}";
    private string? CurrentUserId => Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public override async Task OnConnectedAsync()
    {
        var userId = CurrentUserId;
        if (string.IsNullOrWhiteSpace(userId))
            throw new HubException("Unauthorized");

        presence.AddConnection(userId, Context.ConnectionId);
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupFor(userId));
        await Clients.All.SendAsync("Presence", userId, "online");

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? ex)
    {
        var userId = CurrentUserId;
        if (!string.IsNullOrWhiteSpace(userId))
        {
            var isNowOffline = presence.RemoveConnection(userId, Context.ConnectionId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupFor(userId));

            if (isNowOffline)
            {
                var u = await db.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (u is not null) { u.LastSeenAt = DateTimeOffset.UtcNow; await db.SaveChangesAsync(); }
                await Clients.All.SendAsync("Presence", userId, "offline", u?.LastSeenAt);
            }
        }
        await base.OnDisconnectedAsync(ex);
    }

    public async Task SendDirect(string toUserId, string message)
    {
        var fromUserId = CurrentUserId ?? throw new HubException("Unauthorized");

        var entity = new Message
        {
            FromUserId = fromUserId,
            ToUserId = toUserId,
            Text = message,
            SentAt = DateTimeOffset.UtcNow
        };

        db.Messages.Add(entity);
        await db.SaveChangesAsync();

        await Clients.Group(GroupFor(toUserId)).SendAsync("DirectMessage", entity);
        await Clients.Group(GroupFor(fromUserId)).SendAsync("Echo", entity);
    }

    public async Task Typing(string toUserId, bool isTyping)
    {
        var fromUserId = CurrentUserId ?? throw new HubException("Unauthorized");
        await Clients.Group(GroupFor(toUserId)).SendAsync("Typing", new { fromUserId, isTyping });
    }

    public async Task MarkDelivered(long messageId)
    {
        var m = await db.Messages.FindAsync(messageId);
        if (m is null) return;
        m.Delivered = true; m.DeliveredAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        await Clients.Group(GroupFor(m.FromUserId)).SendAsync("Delivered", m.Id, m.DeliveredAt);
    }

    public async Task MarkSeen(long messageId)
    {
        var m = await db.Messages.FindAsync(messageId);
        if (m is null) return;
        m.Seen = true; m.SeenAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        await Clients.Group(GroupFor(m.FromUserId)).SendAsync("Seen", m.Id, m.SeenAt);
    }
}
