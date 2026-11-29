using System.Net;
using System.Net.Http.Json;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

public sealed class ProductsByCategoryTests(TechShopHttpClient api) : IClassFixture<TechShopHttpClient>
{
    [Fact]
    public async Task ListProductsByCategory_ReturnsExactlyTheMatchingProducts()
    {
        using var listResponse = await api.GetAsync("products");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal("application/json", listResponse.Content.Headers.ContentType?.MediaType);

        var catalog = await listResponse.Content.ReadFromJsonAsync<Product[]>();
        Assert.NotNull(catalog);
        Assert.NotEmpty(catalog);
        var categoryId = catalog[0].CategoryId;
        Assert.Contains(catalog, product => product.CategoryId != categoryId);

        var expectedIds = catalog
            .Where(product => product.CategoryId == categoryId)
            .Select(product => product.Id)
            .Order()
            .ToArray();

        using var response = await api.GetAsync($"products/category/{categoryId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var products = await response.Content.ReadFromJsonAsync<Product[]>();
        Assert.NotNull(products);
        var actualIds = products.Select(product => product.Id).Order().ToArray();

        Assert.Equal(expectedIds, actualIds);
        foreach (var product in products)
        {
            Assert.Equal(categoryId, product.CategoryId);
            Assert.NotNull(product.Category);
            Assert.Equal(categoryId, product.Category.Id);
        }
    }

    private sealed record Product(int Id, int CategoryId, Category? Category);
    private sealed record Category(int Id);
}
