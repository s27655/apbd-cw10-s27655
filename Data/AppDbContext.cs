using apbd_cw10_s27655.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw10_s27655.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users { get; set; }
    public DbSet<UserNote> Notes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<UserNote>()
            .HasOne(n => n.AppUser)
            .WithMany(u => u.Notes)
            .HasForeignKey(n => n.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
