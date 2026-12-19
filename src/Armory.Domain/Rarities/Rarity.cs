namespace Armory.Domain.Rarities;

public sealed class Rarity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public int? MaxClasses { get; set; }
}
