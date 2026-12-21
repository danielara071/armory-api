using Armory.Application.Resources;
using Armory.Domain.Classes;

namespace Armory.Application.Classes;

public sealed record ClassResult(CharacterClass? Value, IReadOnlyList<ApplicationError> Errors, bool NotFound = false);

public sealed class ClassService(IClassRepository repository)
{
    public Task<IReadOnlyList<CharacterClass>> GetAllAsync(CancellationToken ct) => repository.GetAllAsync(ct);

    public Task<CharacterClass?> GetAsync(int id, CancellationToken ct) => repository.GetAsync(id, ct);

    public async Task<ClassResult> SaveAsync(int? id, string? name, string? description, CancellationToken ct)
    {
        var entity = id.HasValue ? await repository.GetAsync(id.Value, ct) : new CharacterClass();
        if (entity is null)
            return new(null, [], true);

        var errors = new List<ApplicationError>();
        if (string.IsNullOrWhiteSpace(name))
            errors.Add(new("name", ErrorMessages.NameRequired));
        else if (name.Length > 50)
            errors.Add(new("name", ErrorMessages.NameTooLong));
        else if (await repository.NameExistsAsync(name, id, ct))
            errors.Add(new("name", ErrorMessages.NameAlreadyInUse));
        if (description?.Length > 200)
            errors.Add(new("description", ErrorMessages.DescriptionTooLong));
        if (errors.Count > 0)
            return new(null, errors);

        entity.Name = name!;
        entity.Description = description;
        try
        {
            await repository.SaveAsync(entity, !id.HasValue, ct);
        }
        catch (DuplicateClassNameException)
        {
            return new(null, [new("name", ErrorMessages.NameAlreadyInUse)]);
        }
        return new(entity, []);
    }

    public async Task<ClassResult> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await repository.GetAsync(id, ct);
        if (entity is null)
            return new(null, [], true);
        try
        {
            await repository.DeleteAsync(entity, ct);
        }
        catch (ClassHasWeaponsException)
        {
            return new(null, [new(null, ErrorMessages.ClassHasWeapons)]);
        }
        return new(entity, []);
    }
}

public sealed class DuplicateClassNameException : Exception;

public sealed class ClassHasWeaponsException : Exception;
