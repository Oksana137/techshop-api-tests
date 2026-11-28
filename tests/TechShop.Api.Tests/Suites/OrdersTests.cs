using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

[Trait("Suite", "Orders")]
public sealed class OrdersTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    [Trait("Mode", "Local")]
    public async Task Checkout_ResendingTheSameRequest_CreatesOneOrderWithTheExpectedLine()
    {
        var customer = TestCustomer.Create();
        await customer.RegisterAsync(api);
        var token = await customer.SignInAsync(api);
        using var profileResponse = await api.GetAsync("auth/me", token);
        var profile = await ApiAssertions.JsonAsync<UserProfile>(profileResponse, HttpStatusCode.OK);
        using var catalogResponse = await api.GetAsync("products");
        var products = await ApiAssertions.JsonAsync<Product[]>(catalogResponse, HttpStatusCode.OK);
        var product = Assert.Single(products, item => item.Name == "Galaxy S23 Ultra");

        const int quantity = 2;
        const int expectedTotal = 2398;
        var checkout = new
        {
            products = new[] { new { id = product.Id, quantity } },
            total = expectedTotal
        };
        var key = Guid.NewGuid().ToString("N");

        using var createResponse = await api.PostAsync("orders", checkout, token, key);
        var created = await ApiAssertions.JsonAsync<OrderReceipt>(createResponse, HttpStatusCode.Created);
        Assert.True(created.Id > 0);
        Assert.Equal(profile.Id, created.UserId);
        Assert.Equal(expectedTotal, created.Total);
        Assert.NotEqual(default(DateOnly), created.Date);

        using var replayResponse = await api.PostAsync("orders", checkout, token, key);
        var replayed = await ApiAssertions.JsonAsync<OrderReceipt>(replayResponse, HttpStatusCode.OK);
        Assert.Equal(created, replayed);

        using var detailsResponse = await api.GetAsync($"orders/{created.Id}", token);
        var details = await ApiAssertions.JsonAsync<OrderDetails>(detailsResponse, HttpStatusCode.OK);
        Assert.Equal(created.Id, details.Id);
        Assert.Equal(created.UserId, details.UserId);
        Assert.Equal(created.Total, details.Total);
        var line = Assert.Single(details.Products);
        Assert.Equal(product.Id, line.Id);
        Assert.Equal(created.Id, line.ProductOrders.OrderId);
        Assert.Equal(product.Id, line.ProductOrders.ProductId);
        Assert.Equal(quantity, line.ProductOrders.Quantity);

        using var historyResponse = await api.GetAsync("orders", token);
        var history = await ApiAssertions.JsonAsync<OrderDetails[]>(historyResponse, HttpStatusCode.OK);
        Assert.Equal(created.Id, Assert.Single(history).Id);
    }

    [Fact]
    [Trait("Mode", "Local")]
    public async Task Checkout_WithAnEmptyCart_ReturnsBadRequestAndCreatesNoOrder()
    {
        var customer = TestCustomer.Create();
        await customer.RegisterAsync(api);
        var token = await customer.SignInAsync(api);

        using var response = await api.PostAsync("orders", new { products = Array.Empty<object>(), total = 100 }, token);

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.BadRequest, "Products and total are required!");
        using var historyResponse = await api.GetAsync("orders", token);
        var history = await ApiAssertions.JsonAsync<OrderDetails[]>(historyResponse, HttpStatusCode.OK);
        Assert.Empty(history);
    }

    [Fact]
    [Trait("Mode", "Smoke")]
    public async Task GetOrderHistory_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var response = await api.GetAsync("orders");

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.Unauthorized, ApiAssertions.AuthenticationRequired);
    }
}
