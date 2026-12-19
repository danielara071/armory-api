using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Armory.AcceptanceTests;

public class RaritiesTests
{
    [Fact]
    public async Task GetRarities_ReturnsCatalogFromDatabase()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/v1/rarities");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rarities = await response.Content.ReadFromJsonAsync<RarityResponse[]>();
        Assert.NotNull(rarities);
        Assert.Collection(rarities,
            rarity => Assert.Equal(new RarityResponse(1, "Común", 1m, 100m, null), rarity),
            rarity => Assert.Equal(new RarityResponse(2, "Rara", 100.01m, 500m, null), rarity),
            rarity => Assert.Equal(new RarityResponse(3, "Épica", 500.01m, 2000m, null), rarity),
            rarity => Assert.Equal(new RarityResponse(4, "Legendaria", 2000.01m, 10000m, 1), rarity));
    }

    private sealed record RarityResponse(int Id, string Name, decimal MinPrice, decimal MaxPrice, int? MaxClasses);
}
