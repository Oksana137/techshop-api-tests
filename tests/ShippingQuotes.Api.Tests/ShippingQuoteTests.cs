using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ShippingQuotes.Api.Tests;

public sealed class ShippingQuoteTests(WebApplicationFactory<Program> application)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string QuoteEndpoint = "/api/shipping-quotes";

    public static TheoryData<decimal, decimal, decimal> ValidQuotes => new()
    {
        { 999.99m, 80m, 1079.99m },
        { 1000m, 0m, 1000m }
    };

    [Theory]
    [MemberData(nameof(ValidQuotes))]
    public async Task CreateQuote_ReturnsExpectedShippingFeeAndTotal(
        decimal subtotal, decimal expectedShippingFee, decimal expectedTotal)
    {
        using var client = application.CreateClient();

        using var response = await client.PostAsJsonAsync(QuoteEndpoint, new { subtotal });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var quote = await response.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.NotNull(quote);
        Assert.Equal(subtotal, quote.RootElement.GetProperty("subtotal").GetDecimal());
        Assert.Equal(expectedShippingFee, quote.RootElement.GetProperty("shippingFee").GetDecimal());
        Assert.Equal(expectedTotal, quote.RootElement.GetProperty("total").GetDecimal());
        Assert.Equal("UAH", quote.RootElement.GetProperty("currency").GetString());
    }

    [Fact]
    public async Task CreateQuote_WithZeroSubtotal_ReturnsFieldValidationError()
    {
        using var client = application.CreateClient();

        using var response = await client.PostAsJsonAsync(QuoteEndpoint, new { subtotal = 0m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal("Subtotal must be greater than zero.", Assert.Single(problem.Errors["subtotal"]));
    }
}
