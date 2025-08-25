using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    public class Message
    {
        [Key]
        public long Id { get; set; }

        /// <summary>Göndərənin User Id-si (Users.Id ilə FK)</summary>
        [Required, MaxLength(64)]
        public string FromUserId { get; set; } = default!;

        /// <summary>Alan tərəfin User Id-si (Users.Id ilə FK)</summary>
        [Required, MaxLength(64)]
        public string ToUserId { get; set; } = default!;

        /// <summary>Mesaj mətni</summary>
        [Required, MaxLength(4000)]
        public string Text { get; set; } = default!;

        /// <summary>Mesajın göndərildiyi an (UTC)</summary>
        [Required]
        public DateTimeOffset SentAt { get; set; } = DateTimeOffset.UtcNow;

        /// <summary>Idempotency üçün müştəri tərəfindən yaradılan unikal işarə (məs., GUID)</summary>
        [MaxLength(64)]
        public string? ClientId { get; set; }

        /// <summary>Çatdırılma/Görüldü statusları (opsional)</summary>
        public bool Delivered { get; set; } = false;
        public DateTimeOffset? DeliveredAt { get; set; }

        public bool Seen { get; set; } = false;
        public DateTimeOffset? SeenAt { get; set; }

        /// <summary>Soft delete üçün (opsional)</summary>
        public DateTimeOffset? DeletedAt { get; set; }

        // --- Naviqasiya (Users cədvəli ilə) ---
        public User? FromUser { get; set; }
        public User? ToUser { get; set; }
    }
}
