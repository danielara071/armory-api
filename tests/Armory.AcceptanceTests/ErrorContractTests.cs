using System.Net;
using System.Net.Http.Json;
using System.Text;
using Armory.Application.Rarities;
using Armory.Domain.Rarities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Armory.AcceptanceTests;

public sealed class ErrorContractTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services =>
                services.Replace(ServiceDescriptor.Scoped<IRarityRepository, FailingRarityRepository>()));
        });

    [Theory]
    [InlineData("{\"name\":", null)]
    [InlineData("null", null)]
    [InlineData("{\"name\":123}", "name")]
    public async Task InvalidBodiesUseValidationContract(string body, string? field)
    {
        using var client = factory.CreateClient();
        using var response = await client.PostAsync("/api/v1/classes", new StringContent(body, Encoding.UTF8, "application/json"));
        await AssertError(response, HttpStatusCode.UnprocessableEntity, field);
    }

    [Fact]
    public async Task InvalidQueryUsesValidationContract()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/v1/weapons?page=abc");
        await AssertError(response, HttpStatusCode.UnprocessableEntity, "page");
    }

    [Theory]
    [InlineData("/unknown", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/classes/not-an-id", HttpStatusCode.NotFound)]
    public async Task MissingRoutesUseErrorContract(string url, HttpStatusCode status)
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(url);
        await AssertError(response, status, null);
    }

    [Fact]
    public async Task UnsupportedMethodUsesErrorContract()
    {
        using var client = factory.CreateClient();
        using var response = await client.DeleteAsync("/api/v1/rarities");
        await AssertError(response, HttpStatusCode.MethodNotAllowed, null);
    }

    [Fact]
    public async Task UnsupportedMediaTypeUsesErrorContract()
    {
        using var client = factory.CreateClient();
        using var response = await client.PostAsync("/api/v1/classes", new StringContent("hello", Encoding.UTF8, "text/plain"));
        await AssertError(response, HttpStatusCode.UnsupportedMediaType, null);
    }

    [Fact]
    public async Task UnhandledExceptionsHideDetails()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/v1/rarities");
        await AssertError(response, HttpStatusCode.InternalServerError, null);
        Assert.DoesNotContain("secret failure", await response.Content.ReadAsStringAsync());
    }

    private static async Task AssertError(HttpResponseMessage response, HttpStatusCode status, string? field)
    {
        Assert.Equal(status, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(body?.Errors);
        Assert.NotEmpty(body.Errors);
        Assert.Contains(body.Errors, error => error.Field == field && !string.IsNullOrWhiteSpace(error.Message));
    }

    public Task InitializeAsync() => Task.CompletedTask;
    public async Task DisposeAsync() => await factory.DisposeAsync();

    private sealed record ErrorResponse(ErrorItem[] Errors);
    private sealed record ErrorItem(string? Field, string Message);
    private sealed class FailingRarityRepository : IRarityRepository
    {
        public Task<IReadOnlyList<Rarity>> GetAllAsync(CancellationToken cancellationToken) =>
            throw new InvalidOperationException("secret failure");
    }
}
