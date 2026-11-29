using System.Net;
using System.Net.Http.Json;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

public sealed class AuthTests(TechShopHttpClient api) : IClassFixture<TechShopHttpClient>
{
    [Fact]
    public async Task GetProfile_WithoutToken_ReturnsUnauthorized()
    {
        using var response = await api.GetAsync("auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("Authentication failed. Please log in.", error.Message);
    }

    private sealed record ErrorResponse(string Message);
}
