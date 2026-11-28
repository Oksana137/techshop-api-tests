using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace TechShop.Api.Tests.Support;

internal static class ApiAssertions
{
    internal const string AuthenticationRequired = "Authentication failed. Please log in.";

    internal static async Task<T> JsonAsync<T>(HttpResponseMessage response, HttpStatusCode expectedStatus)
        where T : class
    {
        Assert.True(response.StatusCode == expectedStatus,
            $"{response.RequestMessage?.Method} {response.RequestMessage?.RequestUri?.AbsolutePath}: "
            + $"expected HTTP {(int)expectedStatus}, got {(int)response.StatusCode}.");
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content.ReadFromJsonAsync<T>();
        Assert.NotNull(body);
        return body;
    }

    internal static async Task ErrorAsync(
        HttpResponseMessage response, HttpStatusCode expectedStatus, string expectedMessage)
    {
        var error = await JsonAsync<ApiMessage>(response, expectedStatus);
        Assert.Equal(expectedMessage, error.Message);
    }
}
