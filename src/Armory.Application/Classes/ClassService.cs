using Armory.Domain.Classes;

namespace Armory.Application.Classes;

public sealed record ClassError(string? Field, string Message);
public sealed record ClassResult(CharacterClass? Value, IReadOnlyList<ClassError> Errors, bool NotFound = false);

public sealed class ClassService(IClassRepository repository)
{
    public Task<IReadOnlyList<CharacterClass>> GetAllAsync(CancellationToken ct) => repository.GetAllAsync(ct);
    public Task<CharacterClass?> GetAsync(int id, CancellationToken ct) => repository.GetAsync(id, ct);

    public async Task<ClassResult> SaveAsync(int? id, string? name, string? description, CancellationToken ct)
    {
        var entity = id.HasValue ? await repository.GetAsync(id.Value, ct) : new CharacterClass();
        if (entity is null) return new(null, [], true);

        var errors = new List<ClassError>();
        if (string.IsNullOrWhiteSpace(name)) errors.Add(new("name", "El nombre es requerido"));
        else if (name.Length > 50) errors.Add(new("name", "El nombre no puede superar 50 caracteres"));
        else if (await repository.NameExistsAsync(name, id, ct)) errors.Add(new("name", "El nombre ya está en uso"));
        if (description?.Length > 200) errors.Add(new("description", "La descripción no puede superar 200 caracteres"));
        if (errors.Count > 0) return new(null, errors);

        entity.Name = name!;
        entity.Description = description;
        try { await repository.SaveAsync(entity, !id.HasValue, ct); }
        catch (DuplicateClassNameException) { return new(null, [new("name", "El nombre ya está en uso")]); }
        return new(entity, []);
    }

    public async Task<ClassResult> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await repository.GetAsync(id, ct);
        if (entity is null) return new(null, [], true);
        try { await repository.DeleteAsync(entity, ct); }
        catch (ClassHasWeaponsException) { return new(null, [new(null, "No se puede eliminar una clase con armas asignadas")]); }
        return new(entity, []);
    }
}

public sealed class DuplicateClassNameException : Exception;

public sealed class ClassHasWeaponsException : Exception;
