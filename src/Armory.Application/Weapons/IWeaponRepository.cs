using Armory.Domain.Weapons;
using Armory.Domain.Rarities;

namespace Armory.Application.Weapons;

public interface IWeaponRepository
{
    Task<(IReadOnlyList<Weapon> Items, int Total)> ListAsync(string? name, int? classId, int? rarityId, int page, int pageSize, CancellationToken ct);
    Task<Weapon?> GetAsync(int id, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct);
    Task<Rarity?> GetRarityAsync(int id, CancellationToken ct);
    Task<int> CountClassesAsync(int[] ids, CancellationToken ct);
    Task SaveAsync(Weapon weapon, int[] classIds, bool isNew, CancellationToken ct);
    Task DeleteAsync(Weapon weapon, CancellationToken ct);
}

public sealed class DuplicateWeaponNameException : Exception;
public sealed class WeaponReferenceException : Exception;
