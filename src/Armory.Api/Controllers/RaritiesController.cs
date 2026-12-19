using Armory.Application.Rarities;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/rarities")]
public sealed class RaritiesController(IRarityRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var rarities = await repository.GetAllAsync(cancellationToken);
        return Ok(rarities);
    }
}
