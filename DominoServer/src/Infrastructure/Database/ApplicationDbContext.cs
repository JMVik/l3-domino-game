using Infrastructure.Database.Entities;
using Infrastructure.Database.Entities.JoinEntities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<GameEntity> Games => Set<GameEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        SetUserEntity(builder);
        SetGameEntity(builder);
    }

    private static void SetUserEntity(ModelBuilder builder)
    {
        builder.Entity<UserEntity>(entity =>
        {
            entity.HasMany(u => u.Games)
                .WithMany(g => g.Users)
                .UsingEntity<UserGameEntity>();
        });
    }

    private static void SetGameEntity(ModelBuilder builder)
    {
        builder.Entity<GameEntity>(entity =>
        {
            entity.HasMany(g => g.Users)
                .WithMany(u => u.Games)
                .UsingEntity<UserGameEntity>();
        });
    }
}
