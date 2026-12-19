using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Reqnroll;

namespace Armory.AcceptanceTests.Steps;

[Binding]
[Scope(Tag = "rarities")]
public sealed class RaritySteps
{
    private readonly WebApplicationFactory<Program> factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
    private HttpClient client = null!;
    private HttpResponseMessage response = null!;

    [BeforeScenario]
    public void Setup() => client = factory.CreateClient();

    [When("consulto el catálogo de rarezas")]
    public async Task GetCatalog() => response = await client.GetAsync("/api/v1/rarities");

    [Then("recibo las cuatro rarezas con sus rangos y máximo de clases")]
    public async Task VerifyCatalog()
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rarities = await response.Content.ReadFromJsonAsync<RarityResponse[]>();
        Assert.NotNull(rarities);
        Assert.Collection(rarities,
            rarity => Assert.Equal(new RarityResponse(1, "Común", 1m, 100m, null), rarity),
            rarity => Assert.Equal(new RarityResponse(2, "Rara", 100.01m, 500m, null), rarity),
            rarity => Assert.Equal(new RarityResponse(3, "Épica", 500.01m, 2000m, null), rarity),
            rarity => Assert.Equal(new RarityResponse(4, "Legendaria", 2000.01m, 10000m, 1), rarity));
    }

    [AfterScenario]
    public async Task Cleanup()
    {
        response?.Dispose();
        client?.Dispose();
        await factory.DisposeAsync();
    }

    private sealed record RarityResponse(int Id, string Name, decimal MinPrice, decimal MaxPrice, int? MaxClasses);
}
