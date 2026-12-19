namespace Armory.Domain.Classes;

public sealed class CharacterClass
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
