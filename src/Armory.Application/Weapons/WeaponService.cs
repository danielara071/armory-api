using Armory.Application.Classes;
using Armory.Domain.Weapons;
using System.Globalization;

namespace Armory.Application.Weapons;

public sealed record WeaponInput(string? Name, string? Description, int? RarityId, decimal? Price, int[]? Classes);
public sealed record NamedItem(int Id, string Name);
public sealed record WeaponView(int Id, string Name, string? Description, decimal Price, NamedItem Rarity, IReadOnlyList<NamedItem> Classes);
public sealed record WeaponPage(IReadOnlyList<WeaponView> Items, int Page, int PageSize, int TotalCount);
public sealed record WeaponResult(WeaponView? Value, IReadOnlyList<ClassError> Errors, bool NotFound = false);

public sealed class WeaponService(IWeaponRepository repository)
{
    private static WeaponView View(Weapon w) => new(w.Id, w.Name, w.Description, w.Price,
        new(w.Rarity.Id, w.Rarity.Name), w.WeaponClasses.OrderBy(c => c.ClassId).Select(c => new NamedItem(c.ClassId, c.Class.Name)).ToArray());

    public async Task<WeaponPage> ListAsync(string? name, int? classId, int? rarityId, int page, int pageSize, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(name, classId, rarityId, page, pageSize, ct);
        return new(items.Select(View).ToArray(), page, pageSize, total);
    }
    public async Task<WeaponView?> GetAsync(int id, CancellationToken ct)
    {
        var entity = await repository.GetAsync(id, ct);
        return entity is null ? null : View(entity);
    }
    public async Task<WeaponResult> SaveAsync(int? id, WeaponInput input, CancellationToken ct)
    {
        var entity = id.HasValue ? await repository.GetAsync(id.Value, ct) : new Weapon();
        if (entity is null) return new(null, [], true);
        var errors = new List<ClassError>();
        if (string.IsNullOrWhiteSpace(input.Name)) errors.Add(new("name", "El nombre es requerido"));
        else if (input.Name.Length > 50) errors.Add(new("name", "El nombre no puede superar 50 caracteres"));
        else if (await repository.NameExistsAsync(input.Name, id, ct)) errors.Add(new("name", "El nombre ya está en uso"));
        if (input.Description?.Length > 200) errors.Add(new("description", "La descripción no puede superar 200 caracteres"));
        var rarity = input.RarityId.HasValue ? await repository.GetRarityAsync(input.RarityId.Value, ct) : null;
        if (rarity is null) errors.Add(new("rarityId", "La rareza no existe"));
        if (!input.Price.HasValue) errors.Add(new("price", "El precio es requerido"));
        else if (decimal.Round(input.Price.Value, 2) != input.Price.Value) errors.Add(new("price", "El precio admite máximo 2 decimales"));
        else if (rarity is not null && (input.Price.Value < rarity.MinPrice || input.Price.Value > rarity.MaxPrice))
            errors.Add(new("price", $"El precio debe estar entre {rarity.MinPrice.ToString("F2", CultureInfo.InvariantCulture)} y {rarity.MaxPrice.ToString("F2", CultureInfo.InvariantCulture)} para la rareza {rarity.Name}"));
        var ids = input.Classes ?? [];
        if (ids.Length == 0) errors.Add(new("classes", "Debe seleccionar al menos una clase"));
        else if (ids.Distinct().Count() != ids.Length) errors.Add(new("classes", "Las clases no pueden repetirse"));
        else if (await repository.CountClassesAsync(ids, ct) != ids.Length) errors.Add(new("classes", "Una o más clases no existen"));
        if (rarity?.MaxClasses is int max && ids.Distinct().Count() > max)
            errors.Add(new("classes", $"La rareza {rarity.Name} permite máximo {max} {(max == 1 ? "clase" : "clases")}"));
        if (errors.Count > 0) return new(null, errors);
        entity.Name = input.Name!;
        entity.Description = input.Description;
        entity.RarityId = rarity!.Id;
        entity.Price = input.Price!.Value;
        try { await repository.SaveAsync(entity, ids, !id.HasValue, ct); }
        catch (DuplicateWeaponNameException) { return new(null, [new("name", "El nombre ya está en uso")]); }
        catch (WeaponReferenceException) { return new(null, [new("classes", "Una clase o rareza ya no existe")]); }
        return new(View((await repository.GetAsync(entity.Id, ct))!), []);
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await repository.GetAsync(id, ct);
        if (entity is null) return false;
        await repository.DeleteAsync(entity, ct);
        return true;
    }
}
