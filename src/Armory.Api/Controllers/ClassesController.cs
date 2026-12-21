using Armory.Application;
using Armory.Application.Resources;
using Armory.Application.Classes;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/classes")]
public sealed class ClassesController(ClassService service) : ControllerBase
{
    public sealed record ClassRequest(string? Name, string? Description);

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var entity = await service.GetAsync(id, ct);
        return entity is null ? Missing() : Ok(entity);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ClassRequest request, CancellationToken ct)
    {
        var result = await service.SaveAsync(null, request.Name, request.Description, ct);
        return result.Errors.Count > 0
            ? UnprocessableEntity(new { errors = result.Errors })
            : CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClassRequest request, CancellationToken ct)
    {
        var result = await service.SaveAsync(id, request.Name, request.Description, ct);
        if (result.NotFound)
            return Missing();
        return result.Errors.Count > 0 ? UnprocessableEntity(new { errors = result.Errors }) : Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await service.DeleteAsync(id, ct);
        if (result.NotFound)
            return Missing();
        return result.Errors.Count > 0 ? UnprocessableEntity(new { errors = result.Errors }) : NoContent();
    }

    private NotFoundObjectResult Missing() =>
        NotFound(new { errors = new[] { new ApplicationError(null, ErrorMessages.ClassNotFound) } });
}
