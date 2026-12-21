using Armory.Application;
using Armory.Application.Resources;
using Armory.Application.Weapons;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/weapons")]
public sealed class WeaponsController(WeaponService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? name,
        [FromQuery] int? classId,
        [FromQuery] int? rarityId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var errors = new List<ApplicationError>();
        if (page < 1)
            errors.Add(new("page", ErrorMessages.InvalidPage));
        if (pageSize < 1)
            errors.Add(new("pageSize", ErrorMessages.InvalidPageSize));
        return errors.Count > 0
            ? UnprocessableEntity(new { errors })
            : Ok(await service.ListAsync(name, classId, rarityId, page, pageSize, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var weapon = await service.GetAsync(id, ct);
        return weapon is null ? Missing() : Ok(weapon);
    }

    [HttpPost]
    public async Task<IActionResult> Create(WeaponInput request, CancellationToken ct)
    {
        var result = await service.SaveAsync(null, request, ct);
        return result.Errors.Count > 0
            ? UnprocessableEntity(new { errors = result.Errors })
            : CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, WeaponInput request, CancellationToken ct)
    {
        var result = await service.SaveAsync(id, request, ct);
        if (result.NotFound)
            return Missing();
        return result.Errors.Count > 0 ? UnprocessableEntity(new { errors = result.Errors }) : Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) => await service.DeleteAsync(id, ct) ? NoContent() : Missing();

    private NotFoundObjectResult Missing() =>
        NotFound(new { errors = new[] { new ApplicationError(null, ErrorMessages.WeaponNotFound) } });
}
