using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

[Trait("Mode", "Smoke")]
[Trait("Suite", "ProductsByCategory")]
public sealed class ProductsByCategoryTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    public async Task ListProductsByCategory_ReturnsExactlyTheMatchingProducts()
    {
        using var listResponse = await api.GetAsync("products");
        var catalog = await ApiAssertions.JsonAsync<Product[]>(listResponse, HttpStatusCode.OK);
        Assert.NotEmpty(catalog);
        var categoryId = catalog[0].CategoryId;
        Assert.Contains(catalog, product => product.CategoryId != categoryId);

        var expectedIds = catalog
            .Where(product => product.CategoryId == categoryId)
            .Select(product => product.Id)
            .Order()
            .ToArray();

        using var response = await api.GetAsync($"products/category/{categoryId}");
        var products = await ApiAssertions.JsonAsync<Product[]>(response, HttpStatusCode.OK);
        var actualIds = products.Select(product => product.Id).Order().ToArray();

        Assert.Equal(expectedIds, actualIds);
        foreach (var product in products)
        {
            Assert.Equal(categoryId, product.CategoryId);
            Assert.NotNull(product.Category);
            Assert.Equal(categoryId, product.Category.Id);
        }
    }
}
