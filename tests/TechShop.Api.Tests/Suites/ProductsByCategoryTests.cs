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
        var groups = catalog.GroupBy(product => product.CategoryId).OrderBy(group => group.Key).ToArray();
        Assert.True(groups.Length >= 2, "The seeded catalog must contain products in at least two categories.");
        var selected = groups[0];
        var expectedIds = selected.Select(product => product.Id).Order().ToArray();

        using var response = await api.GetAsync($"products/category/{selected.Key}");

        var products = await ApiAssertions.JsonAsync<Product[]>(response, HttpStatusCode.OK);
        Assert.Equal(expectedIds, products.Select(product => product.Id).Order());
        Assert.All(products, product =>
        {
            Assert.Equal(selected.Key, product.CategoryId);
            Assert.NotNull(product.Category);
            Assert.Equal(selected.Key, product.Category.Id);
        });
    }
}
