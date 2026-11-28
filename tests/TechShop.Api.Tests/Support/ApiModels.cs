namespace TechShop.Api.Tests.Support;

internal sealed record ApiMessage(string Message);
internal sealed record TokenResponse(string Token);
internal sealed record Category(int Id);
internal sealed record Product(int Id, string Name, int CategoryId, Category Category);
internal sealed record UserProfile(int Id);
internal sealed record OrderReceipt(int Id, int UserId, DateOnly Date, int Total);
internal sealed record OrderDetails(int Id, int UserId, int Total, OrderedProduct[] Products);
internal sealed record OrderedProduct(int Id, OrderLine ProductOrders);
internal sealed record OrderLine(int OrderId, int ProductId, int Quantity);
