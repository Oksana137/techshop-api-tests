using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

[Trait("Suite", "Users")]
public sealed class UsersTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    [Trait("Mode", "Smoke")]
    public async Task ListUsers_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var response = await api.GetAsync("users");

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.Unauthorized, ApiAssertions.AuthenticationRequired);
    }

    [Fact]
    [Trait("Mode", "Local")]
    public async Task ListUsers_AsACustomer_ReturnsForbidden()
    {
        var customer = TestCustomer.Create();
        await customer.RegisterAsync(api);
        var token = await customer.SignInAsync(api);

        using var response = await api.GetAsync("users", token);

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.Forbidden, "Administrator access required.");
    }
}
