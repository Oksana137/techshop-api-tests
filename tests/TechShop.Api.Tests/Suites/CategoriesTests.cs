using System.Net;
using TechShop.Api.Tests.Support;
using Xunit;

namespace TechShop.Api.Tests.Suites;

[Trait("Mode", "Smoke")]
[Trait("Suite", "Categories")]
public sealed class CategoriesTests(TechShopApi api) : IClassFixture<TechShopApi>
{
    [Fact]
    public async Task GetCategory_ReturnsTheSameCategoryAsTheList()
    {
        using var listResponse = await api.GetAsync("categories");
        var categories = await ApiAssertions.JsonAsync<Category[]>(listResponse, HttpStatusCode.OK);
        Assert.NotEmpty(categories);
        Assert.Equal(categories.Length, categories.Select(category => category.Id).Distinct().Count());
        var expected = categories.MinBy(category => category.Id)!;
        Assert.False(string.IsNullOrWhiteSpace(expected.Name));

        using var response = await api.GetAsync($"categories/{expected.Id}");

        var actual = await ApiAssertions.JsonAsync<Category>(response, HttpStatusCode.OK);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task GetCategory_WithUnknownId_ReturnsNotFound()
    {
        using var listResponse = await api.GetAsync("categories");
        var categories = await ApiAssertions.JsonAsync<Category[]>(listResponse, HttpStatusCode.OK);
        var ids = categories.Select(category => category.Id).ToHashSet();
        var missingId = Enumerable.Range(1, ids.Count + 1).First(id => !ids.Contains(id));

        using var response = await api.GetAsync($"categories/{missingId}");

        await ApiAssertions.ErrorAsync(response, HttpStatusCode.NotFound, "Category not found.");
    }
}
