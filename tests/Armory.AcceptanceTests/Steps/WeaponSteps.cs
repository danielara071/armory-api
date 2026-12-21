using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Armory.Application.Weapons;
using Armory.Domain.Classes;
using Armory.Domain.Weapons;
using Armory.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Armory.AcceptanceTests.Steps;

[Binding]
[Scope(Tag = "weapons")]
public sealed class WeaponSteps
{
    private readonly WebApplicationFactory<Program> factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
    private readonly string prefix = "W" + Guid.NewGuid().ToString("N")[..12];
    private readonly List<int> classIds = [];
    private HttpClient client = null!;
    private int weaponId;
    private HttpResponseMessage response = null!;
    private HttpResponseMessage second = null!;
    private HttpResponseMessage third = null!;
    private string invalidScenario = "";

    [BeforeScenario]
    public void Setup() =>
        client = factory.CreateClient();

    [Given("dos clases disponibles para armas")]
    public async Task Classes()
    {
        await AddClasses("A", "B");
    }

    [Given("cuatro clases disponibles para armas")]
    public async Task FourClasses()
    {
        await Classes();
        await AddClasses("C", "D");
    }

    private async Task AddClasses(params string[] suffixes)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        var classes = suffixes.Select(suffix => new CharacterClass { Name = prefix + suffix }).ToArray();
        db.Classes.AddRange(classes);
        await db.SaveChangesAsync();
        classIds.AddRange(classes.Select(c => c.Id));
    }

    private WeaponInput Input(string? name = null) => new(name ?? prefix, "Inicial", 1, 15m, classIds.ToArray());

    [Given("un arma común asignada a ambas clases")]
    public async Task ExistingWeapon()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        var weapon = new Weapon
        {
            Name = prefix,
            Description = "Inicial",
            Price = 15m,
            RarityId = 1,
            WeaponClasses = classIds.Select(id => new WeaponClass { ClassId = id }).ToList()
        };
        db.Weapons.Add(weapon);
        await db.SaveChangesAsync();
        weaponId = weapon.Id;
    }

    [When("creo un arma común para ambas clases")]
    public async Task Create() =>
        response = await client.PostAsJsonAsync("/api/v1/weapons", Input());

    [Then("el arma se guarda y se muestra con rareza y clases")]
    public async Task Created()
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var weapon = (await response.Content.ReadFromJsonAsync<WeaponView>())!;
        weaponId = weapon.Id;
        Assert.Equal("Común", weapon.Rarity.Name);
        Assert.Equal(classIds.Order(), weapon.Classes.Select(c => c.Id).Order());
        Assert.All(weapon.Classes, c => Assert.False(string.IsNullOrWhiteSpace(c.Name)));
        var get = await client.GetFromJsonAsync<WeaponView>($"/api/v1/weapons/{weaponId}");
        Assert.Equal(weapon.Name, get!.Name);
        Assert.Equal(weapon.Rarity, get.Rarity);
        Assert.Equal(weapon.Classes, get.Classes);
        Assert.Equal(2, (await ReadWeapon())!.WeaponClasses.Count);
    }

    [Then("el arma se guarda y se muestra con las cuatro clases")]
    public async Task CreatedForFourClasses()
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var weapon = (await response.Content.ReadFromJsonAsync<WeaponView>())!;
        weaponId = weapon.Id;
        Assert.Equal(classIds.Order(), weapon.Classes.Select(c => c.Id).Order());
        Assert.Equal(4, (await ReadWeapon())!.WeaponClasses.Count);
    }

    [When("cambio el arma a rara y le quito una clase")]
    public async Task Update()
    {
        var input = Input() with
        {
            RarityId = 2,
            Price = 400m,
            Classes = [classIds[0]]
        };
        response = await client.PutAsJsonAsync($"/api/v1/weapons/{weaponId}", input);
    }

    [Then("el arma conserva los cambios en la base de datos")]
    public async Task Updated()
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var weapon = (await ReadWeapon())!;
        Assert.Equal(2, weapon.RarityId);
        Assert.Equal(400m, weapon.Price);
        Assert.Equal(classIds[0], Assert.Single(weapon.WeaponClasses).ClassId);
        var view = (await response.Content.ReadFromJsonAsync<WeaponView>())!;
        Assert.Equal("Rara", view.Rarity.Name);
    }

    [When("elimino el arma")]
    public async Task Delete() =>
        response = await client.DeleteAsync($"/api/v1/weapons/{weaponId}");

    [Then("el arma desaparece y sus clases permanecen")]
    public async Task Deleted()
    {
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await ReadWeapon());
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        Assert.Equal(2, await db.Classes.CountAsync(c => classIds.Contains(c.Id)));
    }

    [When("intento eliminar una clase asignada")]
    public async Task DeleteClass() =>
        response = await client.DeleteAsync($"/api/v1/classes/{classIds[1]}");

    [Then("la eliminación de clase se rechaza y la clase permanece")]
    public async Task ClassRejected()
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("errors")[0].GetProperty("field").ValueKind);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/v1/classes/{classIds[1]}")).StatusCode);
    }

    [When("quito la clase del arma y vuelvo a eliminarla")]
    public async Task UnassignAndDelete()
    {
        var edit = await client.PutAsJsonAsync($"/api/v1/weapons/{weaponId}", Input() with
        {
            Classes = [classIds[0]]
        });
        Assert.Equal(HttpStatusCode.OK, edit.StatusCode);
        response = await client.DeleteAsync($"/api/v1/classes/{classIds[1]}");
    }

    [Then("la clase se elimina correctamente")]
    public void ClassDeleted() =>
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

    [When("intento crear y editar un arma con el caso {string}")]
    public async Task Invalid(string scenario)
    {
        invalidScenario = scenario;
        var input = InvalidInput(scenario);
        var targetId = scenario == "nombre duplicado" ? await AddOtherWeapon() : weaponId;

        second = await client.PutAsJsonAsync($"/api/v1/weapons/{targetId}", input);
        response = await client.PostAsJsonAsync("/api/v1/weapons", input);
    }

    private WeaponInput InvalidInput(string scenario)
    {
        var input = Input(prefix + "nuevo");
        return scenario switch
        {
            "nombre vacío" => input with { Name = " " },
            "nombre largo" => input with { Name = new string('a', 51) },
            "nombre duplicado" => Input(),
            "descripción larga" => input with { Description = new string('a', 201) },
            "rareza inexistente" => input with { RarityId = int.MaxValue },
            "precio ausente" => input with { Price = null },
            "precio fuera rango" => input with { Price = 150m },
            "precio con decimales" => input with { Price = 1.001m },
            "sin clases" => input with { Classes = [] },
            "clase inexistente" => input with { Classes = [int.MaxValue] },
            "clases repetidas" => input with { Classes = [classIds[0], classIds[0]] },
            "legendaria múltiple" => input with { RarityId = 4, Price = 5000m },
            _ => throw new InvalidOperationException(scenario)
        };
    }

    private async Task<int> AddOtherWeapon()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        var other = new Weapon
        {
            Name = prefix + "otro",
            Price = 15m,
            RarityId = 1,
            WeaponClasses = [new WeaponClass { ClassId = classIds[0] }]
        };
        db.Weapons.Add(other);
        await db.SaveChangesAsync();
        return other.Id;
    }

    [Then("ambas operaciones rechazan el campo {string} y el arma permanece intacta")]
    public async Task InvalidResult(string field)
    {
        var message = invalidScenario switch
        {
            "nombre duplicado" => "El nombre ya está en uso",
            "precio fuera rango" => "El precio debe estar entre 1.00 y 100.00 para la rareza Común",
            "legendaria múltiple" => "La rareza Legendaria permite máximo 1 clase",
            _ => null
        };

        foreach (var result in new[] { response, second })
        {
            await AssertValidationError(result, field, message);
        }

        var entity = (await ReadWeapon())!;
        Assert.Equal(prefix, entity.Name);
        Assert.Equal(1, entity.RarityId);
        Assert.Equal(15m, entity.Price);
        Assert.Equal(2, entity.WeaponClasses.Count);
    }

    private static async Task AssertValidationError(HttpResponseMessage result, string field, string? message = null)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, result.StatusCode);
        using var json = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
        var errors = json.RootElement.GetProperty("errors").EnumerateArray().ToArray();
        Assert.Contains(errors, error => error.GetProperty("field").GetString() == field);
        if (message is not null)
        {
            Assert.Contains(errors, error => error.GetProperty("message").GetString() == message);
        }
    }

    [Given("existen quince armas de prueba con diferentes rarezas y clases")]
    public async Task Fifteen()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        for (var i = 0; i < 15; i++)
        {
            var isCommon = i < 12;
            db.Weapons.Add(new Weapon
            {
                Name = prefix + i.ToString("D2"),
                Price = isCommon ? 10m : 200m,
                RarityId = isCommon ? 1 : 2,
                WeaponClasses = [new WeaponClass { ClassId = classIds[isCommon ? 0 : 1] }]
            });
        }
        await db.SaveChangesAsync();
    }

    [When("filtro armas por nombre, clase y rareza y solicito la segunda página")]
    public async Task Filter() =>
        response = await client.GetAsync($"/api/v1/weapons?name={prefix}&classId={classIds[0]}&rarityId=1&page=2&pageSize=10");

    [Then("recibo los resultados y el total correspondientes")]
    public async Task Filtered()
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = (await response.Content.ReadFromJsonAsync<WeaponPage>())!;
        Assert.Equal(12, page.TotalCount);
        Assert.Equal(2, page.Page);
        Assert.Equal(10, page.PageSize);
        Assert.Equal(2, page.Items.Count);
        Assert.All(page.Items, weapon =>
        {
            Assert.Equal("Común", weapon.Rarity.Name);
            Assert.Equal(classIds[0], Assert.Single(weapon.Classes).Id);
        });
        Assert.All(page.Items, w => Assert.False(string.IsNullOrWhiteSpace(Assert.Single(w.Classes).Name)));
    }

    [When("consulto la segunda página de diez armas de prueba")]
    public async Task PageFifteen() =>
        response = await client.GetAsync($"/api/v1/weapons?name={prefix}&page=2&pageSize=10");

    [Then("recibo cinco armas de un total de quince")]
    public async Task FiveOfFifteen()
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = (await response.Content.ReadFromJsonAsync<WeaponPage>())!;
        Assert.Equal(15, page.TotalCount);
        Assert.Equal(2, page.Page);
        Assert.Equal(10, page.PageSize);
        Assert.Equal(5, page.Items.Count);
    }

    [When("consulto, edito y elimino un arma inexistente")]
    public async Task Missing()
    {
        response = await client.GetAsync("/api/v1/weapons/2147483647");
        second = await client.PutAsJsonAsync("/api/v1/weapons/2147483647", Input());
        third = await client.DeleteAsync("/api/v1/weapons/2147483647");
    }

    [Then("las tres operaciones de armas devuelven 404 con formato de error")]
    public async Task MissingResult()
    {
        foreach (var result in new[] { response, second, third })
        {
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            using var json = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
            Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("errors")[0].GetProperty("field").ValueKind);
        }
    }

    [When("creo un arma de rareza {int} con precio {decimal} para una clase")]
    public async Task CreateAtBoundary(int rarityId, decimal price)
    {
        var input = Input() with
        {
            RarityId = rarityId,
            Price = price,
            Classes = [classIds[0]]
        };
        response = await client.PostAsJsonAsync("/api/v1/weapons", input);
    }

    [Then("la creación de arma se acepta")]
    public async Task BoundaryAccepted()
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var weapon = (await response.Content.ReadFromJsonAsync<WeaponView>())!;
        Assert.Single(weapon.Classes);
        weaponId = weapon.Id;
        Assert.NotNull(await ReadWeapon());
    }

    [When("elimino el arma y después una de sus clases")]
    public async Task DeleteWeaponThenClass()
    {
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/v1/weapons/{weaponId}")).StatusCode);
        response = await client.DeleteAsync($"/api/v1/classes/{classIds[0]}");
    }

    [When("consulto armas con {string} igual a cero")]
    public async Task InvalidPage(string parameter) =>
        response = await client.GetAsync($"/api/v1/weapons?{parameter}=0");

    [Then("la paginación se rechaza en el campo {string}")]
    public async Task InvalidPageResult(string field) =>
        await AssertValidationError(response, field);

    private async Task<Weapon?> ReadWeapon()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        return await db.Weapons.AsNoTracking()
            .Include(w => w.WeaponClasses)
            .SingleOrDefaultAsync(w => w.Id == weaponId);
    }

    [AfterScenario]
    public async Task Cleanup()
    {
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
            await db.Weapons.Where(w => w.Name.StartsWith(prefix)).ExecuteDeleteAsync();
            await db.Classes.Where(c => classIds.Contains(c.Id)).ExecuteDeleteAsync();
        }
        client.Dispose();
        await factory.DisposeAsync();
    }
}
