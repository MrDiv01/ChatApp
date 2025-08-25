using ChatApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Username).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Username).IsUnique(); // <— UNIQUE
            e.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
        });

        b.Entity<Message>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FromUserId).HasMaxLength(64).IsRequired();
            e.Property(x => x.ToUserId).HasMaxLength(64).IsRequired();
            e.Property(x => x.Text).HasMaxLength(4000).IsRequired();

            e.HasOne(x => x.FromUser)
             .WithMany(u => u.SentMessages)
             .HasForeignKey(x => x.FromUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.ToUser)
             .WithMany(u => u.ReceivedMessages)
             .HasForeignKey(x => x.ToUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.FromUserId, x.ToUserId, x.SentAt });
        });
    }
}
