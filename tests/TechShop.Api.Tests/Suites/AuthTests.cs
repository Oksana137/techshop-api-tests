using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

[Trait("Suite", "Auth")]
public sealed class AuthTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    [Trait("Mode", "Local")]
    public async Task RegisterAndLogin_ProducesAProfileForTheNewCustomer()
    {
        var customer = TestCustomer.Create();
        await customer.RegisterAsync(api);
        var token = await customer.SignInAsync(api);

        using var response = await api.GetAsync("auth/me", token);

        var profile = await ApiAssertions.JsonAsync<UserProfile>(response, HttpStatusCode.OK);
        Assert.True(profile.Id > 0);
        Assert.Equal(customer.Email, profile.Email);
        Assert.Equal("user", profile.Role);
    }

    [Fact]
    [Trait("Mode", "Local")]
    public async Task Register_WithAnExistingEmail_ReturnsConflict()
    {
        var customer = TestCustomer.Create();
        await customer.RegisterAsync(api);

        using var response = await api.PostAsync("auth/register", customer);

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.Conflict,
            "An account with this Email already exists");
    }

    [Fact]
    [Trait("Mode", "Smoke")]
    public async Task GetProfile_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var response = await api.GetAsync("auth/me");

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.Unauthorized, ApiAssertions.AuthenticationRequired);
    }
}
