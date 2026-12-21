using System.Net;
using System.Text.Json;

namespace Armory.AcceptanceTests.Steps;

internal static class ValidationAssertions
{
    internal static async Task AssertValidationError(HttpResponseMessage result, string field, string? message = null)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, result.StatusCode);
        using var json = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
        Assert.Contains(json.RootElement.GetProperty("errors").EnumerateArray(), error =>
        {
            var text = error.GetProperty("message").GetString();
            return error.GetProperty("field").GetString() == field &&
                !string.IsNullOrWhiteSpace(text) && (message is null || text == message);
        });
    }
}
