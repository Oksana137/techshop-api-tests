using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

public sealed class AuthTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    public async Task GetProfile_WithoutToken_ReturnsUnauthorized()
    {
        using var response = await api.GetAsync("auth/me");

        var error = await ApiAssertions.JsonAsync<ApiMessage>(response, HttpStatusCode.Unauthorized);
        Assert.Equal("Authentication failed. Please log in.", error.Message);
    }
}
