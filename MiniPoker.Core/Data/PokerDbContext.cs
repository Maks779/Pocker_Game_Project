using Microsoft.EntityFrameworkCore;
using MiniPoker.Core.Models;

namespace MiniPoker.Core.Data;

/// <summary>
/// Entity Framework database context for the poker application.
/// Uses SQLite for persistent storage.
/// </summary>
public class PokerDbContext : DbContext
{
    public DbSet<PlayerEntity> Players { get; set; } = null!;
    public DbSet<GameRecord> GameRecords { get; set; } = null!;

    public PokerDbContext(DbContextOptions<PokerDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Creates a default context using SQLite.
    /// </summary>
    public static PokerDbContext CreateDefault()
    {
        var options = new DbContextOptionsBuilder<PokerDbContext>()
            .UseSqlite("Data Source=minipoker.db")
            .Options;

        var context = new PokerDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlayerEntity>(entity =>
        {
            entity.HasIndex(p => p.Name).IsUnique();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(50);
            entity.Property(p => p.Chips).HasDefaultValue(1000);
        });

        modelBuilder.Entity<GameRecord>(entity =>
        {
            entity.HasIndex(g => g.PlayedAt);
            entity.HasIndex(g => g.PlayerId);
        });
    }
}
