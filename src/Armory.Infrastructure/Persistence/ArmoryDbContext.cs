using Armory.Domain.Rarities;
using Armory.Domain.Classes;
using Microsoft.EntityFrameworkCore;

namespace Armory.Infrastructure.Persistence;

public sealed class ArmoryDbContext(DbContextOptions<ArmoryDbContext> options) : DbContext(options)
{
    public DbSet<CharacterClass> Classes => Set<CharacterClass>();
    public DbSet<Rarity> Rarities => Set<Rarity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CharacterClass>(entity =>
        {
            entity.ToTable("classes", "public");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(c => c.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            entity.HasIndex(c => c.Name).IsUnique();
            entity.Property(c => c.Description).HasColumnName("description").HasMaxLength(200);
        });
        modelBuilder.Entity<Rarity>(entity =>
        {
            entity.ToTable("rarities", "public");
            entity.HasKey(rarity => rarity.Id);
            entity.Property(rarity => rarity.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(rarity => rarity.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            entity.HasIndex(rarity => rarity.Name).IsUnique();
            entity.Property(rarity => rarity.MinPrice).HasColumnName("min_price").HasPrecision(10, 2);
            entity.Property(rarity => rarity.MaxPrice).HasColumnName("max_price").HasPrecision(10, 2);
            entity.Property(rarity => rarity.MaxClasses).HasColumnName("max_classes");
            entity.HasData(
                new Rarity { Id = 1, Name = "Común", MinPrice = 1.00m, MaxPrice = 100.00m },
                new Rarity { Id = 2, Name = "Rara", MinPrice = 100.01m, MaxPrice = 500.00m },
                new Rarity { Id = 3, Name = "Épica", MinPrice = 500.01m, MaxPrice = 2000.00m },
                new Rarity { Id = 4, Name = "Legendaria", MinPrice = 2000.01m, MaxPrice = 10000.00m, MaxClasses = 1 });
        });
    }
}
