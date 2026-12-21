using Armory.Application.Resources;
using Armory.Domain.Weapons;
using System.Globalization;

namespace Armory.Application.Weapons;

public sealed record WeaponInput(string? Name, string? Description, int? RarityId, decimal? Price, int[]? Classes);
public sealed record NamedItem(int Id, string Name);
public sealed record WeaponView(int Id, string Name, string? Description, decimal Price, NamedItem Rarity, IReadOnlyList<NamedItem> Classes);
public sealed record WeaponPage(IReadOnlyList<WeaponView> Items, int Page, int PageSize, int TotalCount);
public sealed record WeaponResult(WeaponView? Value, IReadOnlyList<ApplicationError> Errors, bool NotFound = false);

public sealed class WeaponService(IWeaponRepository repository)
{
    private static WeaponView View(Weapon weapon) => new(
        weapon.Id,
        weapon.Name,
        weapon.Description,
        weapon.Price,
        new(weapon.Rarity.Id, weapon.Rarity.Name),
        weapon.WeaponClasses.OrderBy(c => c.ClassId)
            .Select(c => new NamedItem(c.ClassId, c.Class.Name))
            .ToArray());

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
        if (entity is null)
            return new(null, [], true);
        var errors = new List<ApplicationError>();
        if (string.IsNullOrWhiteSpace(input.Name))
            errors.Add(new("name", ErrorMessages.NameRequired));
        else if (input.Name.Length > 50)
            errors.Add(new("name", ErrorMessages.NameTooLong));
        else if (await repository.NameExistsAsync(input.Name, id, ct))
            errors.Add(new("name", ErrorMessages.NameAlreadyInUse));
        if (input.Description?.Length > 200)
            errors.Add(new("description", ErrorMessages.DescriptionTooLong));

        var rarity = input.RarityId.HasValue ? await repository.GetRarityAsync(input.RarityId.Value, ct) : null;
        if (rarity is null)
            errors.Add(new("rarityId", ErrorMessages.RarityNotFound));
        if (!input.Price.HasValue)
            errors.Add(new("price", ErrorMessages.PriceRequired));
        else if (decimal.Round(input.Price.Value, 2) != input.Price.Value)
            errors.Add(new("price", ErrorMessages.PriceTooManyDecimals));
        else if (rarity is not null && (input.Price.Value < rarity.MinPrice || input.Price.Value > rarity.MaxPrice))
        {
            var message = string.Format(CultureInfo.InvariantCulture, ErrorMessages.PriceOutsideRange,
                rarity.MinPrice, rarity.MaxPrice, rarity.Name);
            errors.Add(new("price", message));
        }

        var ids = input.Classes ?? [];
        if (ids.Length == 0)
            errors.Add(new("classes", ErrorMessages.ClassesRequired));
        else if (ids.Distinct().Count() != ids.Length)
            errors.Add(new("classes", ErrorMessages.DuplicateClasses));
        else if (await repository.CountClassesAsync(ids, ct) != ids.Length)
            errors.Add(new("classes", ErrorMessages.ClassesNotFound));
        if (rarity?.MaxClasses is int max && ids.Distinct().Count() > max)
        {
            var messageFormat = max == 1
                ? ErrorMessages.RarityClassLimitSingular
                : ErrorMessages.RarityClassLimitPlural;
            errors.Add(new("classes", string.Format(messageFormat, rarity.Name, max)));
        }

        if (errors.Count > 0)
            return new(null, errors);

        entity.Name = input.Name!;
        entity.Description = input.Description;
        entity.RarityId = rarity!.Id;
        entity.Price = input.Price!.Value;
        try
        {
            await repository.SaveAsync(entity, ids, !id.HasValue, ct);
        }
        catch (DuplicateWeaponNameException)
        {
            return new(null, [new("name", ErrorMessages.NameAlreadyInUse)]);
        }
        catch (WeaponReferenceException)
        {
            return new(null, [new("classes", ErrorMessages.WeaponReferenceNotFound)]);
        }
        return new(View((await repository.GetAsync(entity.Id, ct))!), []);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await repository.GetAsync(id, ct);
        if (entity is null)
            return false;
        await repository.DeleteAsync(entity, ct);
        return true;
    }
}
