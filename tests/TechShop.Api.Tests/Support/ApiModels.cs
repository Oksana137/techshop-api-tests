namespace TechShop.Api.Tests.Support;

internal sealed record ApiMessage(string Message);
internal sealed record Category(int Id);
internal sealed record Product(int Id, int CategoryId, Category Category);
