using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

[Trait("Suite", "Auth")]
public sealed class AuthTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    [Trait("Mode", "Local")]
    public async Task Register_WithAnExistingEmail_ReturnsConflict()
    {
        var customer = TestCustomer.Create();
        await customer.RegisterAsync(api);

        using var response = await api.PostAsync("auth/register", customer);

        var error = await ApiAssertions.JsonAsync<ApiMessage>(response, HttpStatusCode.Conflict);
        Assert.Equal("An account with this Email already exists", error.Message);
    }
}
