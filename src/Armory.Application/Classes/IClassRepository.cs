using Armory.Domain.Classes;

namespace Armory.Application.Classes;

public interface IClassRepository
{
    Task<IReadOnlyList<CharacterClass>> GetAllAsync(CancellationToken cancellationToken);
    Task<CharacterClass?> GetAsync(int id, CancellationToken cancellationToken);
    Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken cancellationToken);
    Task SaveAsync(CharacterClass entity, bool isNew, CancellationToken cancellationToken);
    Task DeleteAsync(CharacterClass entity, CancellationToken cancellationToken);
}
