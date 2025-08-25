using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChatApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController(AppDbContext db) : ControllerBase
{
    public record SendDto(string FromUserId, string ToUserId, string Message);

    public record UnreadSummaryItem(string UserId, int Count, DateTimeOffset? LastAt, string? LastText);

    [HttpGet("unread-summary")]
    public async Task<IActionResult> GetUnreadSummary()
    {
        var meId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(meId)) return Unauthorized();

        var list = await db.Messages
            .Where(m => m.ToUserId == meId && !m.Seen)
            .GroupBy(m => m.FromUserId)
            .Select(g => new UnreadSummaryItem(
                g.Key,
                g.Count(),
                g.Max(m => m.SentAt),
                g.OrderByDescending(m => m.SentAt).Select(m => m.Text).FirstOrDefault()
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendDto dto)
    {
        var entity = new Message
        {
            FromUserId = dto.FromUserId,
            ToUserId = dto.ToUserId,
            Text = dto.Message,
            SentAt = DateTimeOffset.UtcNow
        };
        db.Messages.Add(entity);
        await db.SaveChangesAsync();
        return Ok(entity);
    }

    // iki istifadəçi arasındakı tarixçə (pager ilə)
    [HttpGet("history")]
    public async Task<IActionResult> History(
        [FromQuery] string userA,
        [FromQuery] string userB,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30)
    {
        var q = db.Messages.AsNoTracking()
            .Where(m => (m.FromUserId == userA && m.ToUserId == userB) ||
                        (m.FromUserId == userB && m.ToUserId == userA))
            .OrderByDescending(m => m.SentAt); // son göndərilənlər əvvəl

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Ok(new { total, page, pageSize, items = items.OrderBy(m => m.SentAt) });
    }

    [HttpGet("start")]
    public async Task<IActionResult> StartChat([FromQuery] string fromUserId, [FromQuery] string toUserId)
    {
        var fromUser = await db.Users.FindAsync(fromUserId);
        var toUser = await db.Users.FindAsync(toUserId);

        if (fromUser is null || toUser is null)
            return NotFound("User tapılmadı");

       
        return Ok(new
        {
            Message = $"Chat started between {fromUser.DisplayName} and {toUser.DisplayName}",
            From = fromUser,
            To = toUser
        });
    }

}
