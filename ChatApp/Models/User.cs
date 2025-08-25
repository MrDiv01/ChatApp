using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models;

public class User
{
    [Key, MaxLength(64)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required, MaxLength(50)]
    public string Username { get; set; } = default!;          // login üçün

    [Required, MaxLength(100)]
    public string DisplayName { get; set; } = default!;

    [Required]
    public string PasswordHash { get; set; } = default!;      // BCrypt

    public string? AvatarUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastSeenAt { get; set; }

    public ICollection<Message> SentMessages { get; set; } = new List<Message>();
    public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
}
