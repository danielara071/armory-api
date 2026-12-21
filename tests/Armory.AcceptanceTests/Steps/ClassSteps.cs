using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Armory.Domain.Classes;
using Armory.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Armory.AcceptanceTests.Steps;

[Binding]
[Scope(Tag = "classes")]
public sealed class ClassSteps
{
    private readonly WebApplicationFactory<Program> factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
    private readonly List<int> ids = [];
    private HttpClient client = null!;
    private string name = "Test-" + Guid.NewGuid();
    private int id;
    private HttpResponseMessage response = null!;
    private HttpResponseMessage second = null!;
    private HttpResponseMessage third = null!;

    [BeforeScenario]
    public void Setup() =>
        client = factory.CreateClient();

    private async Task<int> Add(string value)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        var entity = new CharacterClass { Name = value, Description = "Original" };
        db.Classes.Add(entity);
        await db.SaveChangesAsync();
        ids.Add(entity.Id);
        return entity.Id;
    }

    [Given("una clase nueva con nombre único")]
    public void NewClass()
    {
    }

    [Given("una clase existente con nombre único")]
    public async Task ExistingClass() =>
        id = await Add(name);

    [Given("dos clases existentes con nombres únicos")]
    public async Task TwoClasses()
    {
        await Add(name);
        id = await Add("Test-" + Guid.NewGuid());
    }

    [When("creo la clase")]
    public async Task Create() =>
        response = await client.PostAsJsonAsync("/api/v1/classes", new { name, description = "Original" });

    [Then("la respuesta es 201 y la clase está guardada")]
    public async Task Created()
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var entity = (await response.Content.ReadFromJsonAsync<CharacterClass>())!;
        id = entity.Id;
        ids.Add(id);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(name, (await Find())!.Name);
    }

    [When("consulto la clase y el listado")]
    public async Task GetBoth()
    {
        response = await client.GetAsync($"/api/v1/classes/{id}");
        second = await client.GetAsync("/api/v1/classes");
    }

    [Then("ambos contienen la clase")]
    public async Task BothContainClass()
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Original", (await response.Content.ReadFromJsonAsync<CharacterClass>())!.Description);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Contains((await second.Content.ReadFromJsonAsync<CharacterClass[]>())!, c => c.Id == id && c.Name == name);
    }

    [When("edito la clase con datos válidos")]
    public async Task Update() =>
        response = await client.PutAsJsonAsync($"/api/v1/classes/{id}", new { name, description = "Editada" });

    [Then("la respuesta es 200 y los cambios están guardados")]
    public async Task Updated()
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Editada", (await Find())!.Description);
    }

    [When("elimino la clase")]
    public async Task Delete() =>
        response = await client.DeleteAsync($"/api/v1/classes/{id}");

    [Then("la respuesta es 204 y la clase ya no existe")]
    public async Task Deleted()
    {
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await Find());
    }

    [When("intento crear y editar usando un nombre existente")]
    public async Task Duplicate()
    {
        var input = new { name };
        response = await client.PostAsJsonAsync("/api/v1/classes", input);
        second = await client.PutAsJsonAsync($"/api/v1/classes/{id}", input);
    }

    [Then("ambas respuestas son 422 con error de nombre y no se modifican los datos")]
    public async Task DuplicateErrors() =>
        await CheckErrors("name", "El nombre ya está en uso");

    [When("intento crear y editar con datos inválidos {string}")]
    public async Task Invalid(string invalid)
    {
        var value = invalid switch
        {
            "nombre vacío" => " ",
            "nombre largo" => new string('a', 51),
            _ => "Test-" + Guid.NewGuid()
        };
        var description = invalid == "descripción larga" ? new string('a', 201) : null;
        var input = new { name = value, description };
        response = await client.PostAsJsonAsync("/api/v1/classes", input);
        second = await client.PutAsJsonAsync($"/api/v1/classes/{id}", input);
    }

    [Then("ambas respuestas son 422 con error en {string} y no se modifican los datos")]
    public async Task InvalidErrors(string field) =>
        await CheckErrors(field, null);

    private async Task CheckErrors(string field, string? message)
    {
        foreach (var result in new[] { response, second })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, result.StatusCode);
            using var json = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
            var error = json.RootElement.GetProperty("errors")
                .EnumerateArray()
                .First(e => e.GetProperty("field").GetString() == field);
            if (message is not null)
                Assert.Equal(message, error.GetProperty("message").GetString());
        }
        Assert.Equal("Original", (await Find())!.Description);
    }

    [When("consulto, edito y elimino una clase inexistente")]
    public async Task Missing()
    {
        response = await client.GetAsync("/api/v1/classes/2147483647");
        second = await client.PutAsJsonAsync("/api/v1/classes/2147483647", new { name });
        third = await client.DeleteAsync("/api/v1/classes/2147483647");
    }

    [Then("las tres respuestas son 404 con formato de error")]
    public async Task MissingErrors()
    {
        foreach (var result in new[] { response, second, third })
        {
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            using var json = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
            Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("errors")[0].GetProperty("field").ValueKind);
        }
    }

    private async Task<CharacterClass?> Find()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
        return await db.Classes.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id);
    }

    [AfterScenario]
    public async Task Cleanup()
    {
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ArmoryDbContext>();
            await db.Classes.Where(c => ids.Contains(c.Id)).ExecuteDeleteAsync();
        }
        client.Dispose();
        await factory.DisposeAsync();
    }
}
