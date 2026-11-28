# Shipping Quotes API Tests

Three functional test cases for an ASP.NET Core API on .NET 10, using C# and xUnit. The tests send JSON requests to `POST /api/shipping-quotes` through `HttpClient`. `WebApplicationFactory` starts the application in-process, so the only prerequisite is the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

## Run the tests

```sh
git clone https://github.com/Oksana137/shipping-quotes-api-tests.git
cd shipping-quotes-api-tests
dotnet test --configuration Release
```

## Files to review

- [ShippingQuoteTests.cs](tests/ShippingQuotes.Api.Tests/ShippingQuoteTests.cs) contains the HTTP requests, test data, and assertions.
- [Program.cs](src/ShippingQuotes.Api/Program.cs) defines the endpoint and its shipping and validation rules.

## Test cases

Standard shipping costs UAH 80. Shipping is free for subtotals of UAH 1,000 or more.

| Subtotal (UAH) | Expected status | Expected response |
| ---: | --- | --- |
| 999.99 | `200 OK` | Subtotal 999.99, shipping fee 80.00, total 1,079.99, currency UAH |
| 1,000.00 | `200 OK` | Subtotal 1,000.00, shipping fee 0.00, total 1,000.00, currency UAH |
| 0.00 | `400 Bad Request` | `application/problem+json` with a validation error for `subtotal` |
