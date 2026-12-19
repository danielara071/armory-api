using Armory.Domain.Classes;
using Armory.Domain.Rarities;

namespace Armory.Domain.Weapons;

public sealed class Weapon
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int RarityId { get; set; }
    public Rarity Rarity { get; set; } = null!;
    public List<WeaponClass> WeaponClasses { get; set; } = [];
}

public sealed class WeaponClass
{
    public int WeaponId { get; set; }
    public Weapon Weapon { get; set; } = null!;
    public int ClassId { get; set; }
    public CharacterClass Class { get; set; } = null!;
}
