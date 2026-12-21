using Armory.Application.Classes;
using Armory.Domain.Classes;
using Armory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Armory.Infrastructure.Classes;

public sealed class ClassRepository(ArmoryDbContext dbContext) : IClassRepository
{
    public async Task<IReadOnlyList<CharacterClass>> GetAllAsync(CancellationToken ct) =>
        await dbContext.Classes.AsNoTracking().OrderBy(c => c.Id).ToListAsync(ct);

    public Task<CharacterClass?> GetAsync(int id, CancellationToken ct) => dbContext.Classes.FindAsync([id], ct).AsTask();

    public Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct) =>
        dbContext.Classes.AnyAsync(c => c.Name == name && c.Id != exceptId, ct);

    public async Task SaveAsync(CharacterClass entity, bool isNew, CancellationToken ct)
    {
        if (isNew)
            dbContext.Classes.Add(entity);
        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_classes_name"
        })
        {
            throw new DuplicateClassNameException();
        }
    }

    public async Task DeleteAsync(CharacterClass entity, CancellationToken ct)
    {
        dbContext.Classes.Remove(entity);
        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ForeignKeyViolation,
            TableName: "weapon_classes"
        })
        {
            throw new ClassHasWeaponsException();
        }
    }
}
