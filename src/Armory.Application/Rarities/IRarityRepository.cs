using Armory.Domain.Rarities;

namespace Armory.Application.Rarities;

public interface IRarityRepository
{
    Task<IReadOnlyList<Rarity>> GetAllAsync(CancellationToken cancellationToken);
}
