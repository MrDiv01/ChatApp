using ChatApp.Data;
using ChatApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(AppDbContext db, PresenceTracker presence) : ControllerBase
{
    public record UserDto(string Id, string DisplayName, string? AvatarUrl, DateTimeOffset? LastSeenAt, bool IsOnline);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ChatApp.Models.User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return Ok(user);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await db.Users.AsNoTracking().Select(u =>
            new UserDto(u.Id, u.DisplayName, u.AvatarUrl, u.LastSeenAt, false)).ToListAsync();

        // Presence məlumatını inject edirik
        var online = presence.OnlineUserIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var final = list.Select(u => u with { IsOnline = online.Contains(u.Id) });
        return Ok(final);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var u = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (u is null) return NotFound();
        var dto = new UserDto(u.Id, u.DisplayName, u.AvatarUrl, u.LastSeenAt, presence.IsOnline(u.Id));
        return Ok(dto);
    }
}
