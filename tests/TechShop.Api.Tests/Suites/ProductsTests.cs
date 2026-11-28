using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

[Trait("Mode", "Smoke")]
[Trait("Suite", "Products")]
public sealed class ProductsTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    public async Task ListProducts_ReturnsCatalogFieldsAndUniqueIds()
    {
        using var response = await api.GetAsync("products");

        var products = await ApiAssertions.JsonAsync<Product[]>(response, HttpStatusCode.OK);
        Assert.NotEmpty(products);
        Assert.Equal(products.Length, products.Select(product => product.Id).Distinct().Count());
        Assert.All(products, product =>
        {
            Assert.True(product.Id > 0);
            Assert.False(string.IsNullOrWhiteSpace(product.Name));
            Assert.False(string.IsNullOrWhiteSpace(product.Description));
            Assert.True(product.Price >= 0);
            Assert.StartsWith("/img/", product.Image);
            Assert.NotNull(product.Category);
            Assert.Equal(product.CategoryId, product.Category.Id);
            Assert.NotNull(product.Specifications);
        });
    }

    [Fact]
    public async Task GetProduct_ReturnsTheSameProductAndCategoryAsTheCatalog()
    {
        using var listResponse = await api.GetAsync("products");
        var products = await ApiAssertions.JsonAsync<Product[]>(listResponse, HttpStatusCode.OK);
        Assert.NotEmpty(products);
        var expected = products.MinBy(product => product.Id)!;

        using var response = await api.GetAsync($"products/{expected.Id}");

        var actual = await ApiAssertions.JsonAsync<Product>(response, HttpStatusCode.OK);
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.Description, actual.Description);
        Assert.Equal(expected.Price, actual.Price);
        Assert.Equal(expected.Image, actual.Image);
        Assert.Equal(expected.CategoryId, actual.CategoryId);
        Assert.Equal(expected.Category, actual.Category);
        Assert.NotNull(actual.Specifications);
        Assert.Equal<Specification>(expected.Specifications, actual.Specifications);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetProduct_WithNonPositiveId_ReturnsNotFound(int id)
    {
        using var response = await api.GetAsync($"products/{id}");

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.NotFound, "Product not found");
    }
}
