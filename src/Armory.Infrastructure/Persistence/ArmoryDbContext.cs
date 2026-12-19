using Armory.Domain.Rarities;
using Microsoft.EntityFrameworkCore;

namespace Armory.Infrastructure.Persistence;

public sealed class ArmoryDbContext(DbContextOptions<ArmoryDbContext> options) : DbContext(options)
{
    public DbSet<Rarity> Rarities => Set<Rarity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rarity>(entity =>
        {
            entity.ToTable("rarities", "public");
            entity.HasKey(rarity => rarity.Id);
            entity.Property(rarity => rarity.Id).HasColumnName("id");
            entity.Property(rarity => rarity.Name).HasColumnName("name");
            entity.Property(rarity => rarity.MinPrice).HasColumnName("min_price");
            entity.Property(rarity => rarity.MaxPrice).HasColumnName("max_price");
            entity.Property(rarity => rarity.MaxClasses).HasColumnName("max_classes");
        });
    }
}
