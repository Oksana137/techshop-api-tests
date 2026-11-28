using System.Net;
using Xunit;

namespace TechShop.Api.Tests.Support;

internal sealed record TestCustomer(string Email, string Password)
{
    internal static TestCustomer Create() =>
        new($"qa-{Guid.NewGuid():N}@example.test", Guid.NewGuid().ToString("N"));

    internal async Task RegisterAsync(TechShopApi api)
    {
        using var response = await api.PostAsync("auth/register", this);
        var registration = await ApiAssertions.JsonAsync<TokenResponse>(response, HttpStatusCode.Created);
        Assert.False(string.IsNullOrWhiteSpace(registration.Token));
    }

    internal async Task<string> SignInAsync(TechShopApi api)
    {
        using var response = await api.PostAsync("auth/login", this);
        var login = await ApiAssertions.JsonAsync<TokenResponse>(response, HttpStatusCode.OK);
        Assert.False(string.IsNullOrWhiteSpace(login.Token));
        return login.Token;
    }
}
