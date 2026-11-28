using System.Text.Json.Serialization;

namespace TechShop.Api.Tests.Support;

internal sealed record ApiMessage(string Message);
internal sealed record TokenResponse(string Token);
internal sealed record Category(int Id, string Name);
internal sealed record Specification(string Label, string Value);

internal sealed record Product(
    int Id,
    string Name,
    string Description,
    [property: JsonRequired] decimal Price,
    string Image,
    int CategoryId,
    Category Category,
    Specification[] Specifications);

internal sealed record UserProfile(int Id, string Email, string Role);
internal sealed record OrderReceipt(int Id, int UserId, DateOnly Date, int Total);
internal sealed record OrderDetails(int Id, int UserId, DateOnly Date, int Total, OrderedProduct[] Products);
internal sealed record OrderedProduct(int Id, OrderLine ProductOrders);
internal sealed record OrderLine(int OrderId, int ProductId, int Quantity);
