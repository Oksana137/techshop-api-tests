var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/api/shipping-quotes", (ShippingQuoteRequest request) =>
{
    if (request.Subtotal <= 0)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["subtotal"] = ["Subtotal must be greater than zero."]
        });
    }

    const decimal freeShippingThreshold = 1000m;
    const decimal standardShippingFee = 80m;
    var shippingFee = request.Subtotal >= freeShippingThreshold ? 0m : standardShippingFee;

    return Results.Ok(new
    {
        subtotal = request.Subtotal,
        shippingFee,
        total = request.Subtotal + shippingFee,
        currency = "UAH"
    });
});

app.Run();

internal sealed record ShippingQuoteRequest(decimal Subtotal);

public partial class Program { }
