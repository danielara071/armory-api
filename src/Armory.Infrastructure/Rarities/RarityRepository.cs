using Armory.Application.Rarities;
using Armory.Domain.Rarities;
using Armory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Armory.Infrastructure.Rarities;

public sealed class RarityRepository(ArmoryDbContext dbContext) : IRarityRepository
{
    public async Task<IReadOnlyList<Rarity>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Rarities.AsNoTracking().OrderBy(rarity => rarity.Id).ToListAsync(cancellationToken);
}
