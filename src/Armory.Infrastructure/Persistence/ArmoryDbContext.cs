using Armory.Domain.Rarities;
using Armory.Domain.Classes;
using Armory.Domain.Weapons;
using Microsoft.EntityFrameworkCore;

namespace Armory.Infrastructure.Persistence;

public sealed class ArmoryDbContext(DbContextOptions<ArmoryDbContext> options) : DbContext(options)
{
    public DbSet<Weapon> Weapons => Set<Weapon>();
    public DbSet<WeaponClass> WeaponClasses => Set<WeaponClass>();
    public DbSet<CharacterClass> Classes => Set<CharacterClass>();
    public DbSet<Rarity> Rarities => Set<Rarity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Weapon>(entity =>
        {
            entity.ToTable("weapons", "public");
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(w => w.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            entity.HasIndex(w => w.Name).IsUnique();
            entity.Property(w => w.Description).HasColumnName("description").HasMaxLength(200);
            entity.Property(w => w.Price).HasColumnName("price").HasPrecision(10, 2);
            entity.Property(w => w.RarityId).HasColumnName("rarity_id");
            entity.HasOne(w => w.Rarity).WithMany().HasForeignKey(w => w.RarityId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<WeaponClass>(entity =>
        {
            entity.ToTable("weapon_classes", "public");
            entity.HasKey(wc => new { wc.WeaponId, wc.ClassId });
            entity.Property(wc => wc.WeaponId).HasColumnName("weapon_id");
            entity.Property(wc => wc.ClassId).HasColumnName("class_id");
            entity.HasOne(wc => wc.Weapon).WithMany(w => w.WeaponClasses).HasForeignKey(wc => wc.WeaponId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(wc => wc.Class).WithMany().HasForeignKey(wc => wc.ClassId).OnDelete(DeleteBehavior.Restrict);
        });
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
