using Armory.Application.Weapons;
using Armory.Domain.Rarities;
using Armory.Domain.Weapons;
using Armory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Armory.Infrastructure.Weapons;

public sealed class WeaponRepository(ArmoryDbContext db) : IWeaponRepository
{
    private IQueryable<Weapon> WithDetails() => db.Weapons
        .Include(w => w.Rarity)
        .Include(w => w.WeaponClasses)
        .ThenInclude(wc => wc.Class);

    public async Task<(IReadOnlyList<Weapon>, int)> ListAsync(string? name, int? classId, int? rarityId, int page, int pageSize, CancellationToken ct)
    {
        var query = WithDetails().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(w => w.Name.Contains(name));
        if (classId.HasValue)
            query = query.Where(w => w.WeaponClasses.Any(c => c.ClassId == classId));
        if (rarityId.HasValue)
            query = query.Where(w => w.RarityId == rarityId);

        var total = await query.CountAsync(ct);
        var offset = (long)(page - 1) * pageSize;
        var items = offset > int.MaxValue ? [] : await query.OrderBy(w => w.Id).Skip((int)offset).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Weapon?> GetAsync(int id, CancellationToken ct) => WithDetails().SingleOrDefaultAsync(w => w.Id == id, ct);

    public Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct) => db.Weapons.AnyAsync(w => w.Name == name && w.Id != exceptId, ct);

    public Task<Rarity?> GetRarityAsync(int id, CancellationToken ct) => db.Rarities.FindAsync([id], ct).AsTask();

    public Task<int> CountClassesAsync(int[] ids, CancellationToken ct) => db.Classes.CountAsync(c => ids.Contains(c.Id), ct);

    public async Task SaveAsync(Weapon weapon, int[] classIds, bool isNew, CancellationToken ct)
    {
        if (isNew)
            db.Weapons.Add(weapon);
        else
            db.WeaponClasses.RemoveRange(weapon.WeaponClasses.Where(wc => !classIds.Contains(wc.ClassId)));

        var existingIds = weapon.WeaponClasses.Select(wc => wc.ClassId).ToHashSet();
        foreach (var id in classIds.Where(id => !existingIds.Contains(id)))
            weapon.WeaponClasses.Add(new WeaponClass { ClassId = id });

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_weapons_name"
        })
        {
            throw new DuplicateWeaponNameException();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new WeaponReferenceException();
        }
        db.ChangeTracker.Clear();
    }

    public async Task DeleteAsync(Weapon weapon, CancellationToken ct)
    {
        db.Weapons.Remove(weapon);
        await db.SaveChangesAsync(ct);
    }
}
