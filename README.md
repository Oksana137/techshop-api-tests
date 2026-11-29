# TechShop Automated Tests

Three C# tests for the deployed TechShop application on Render. The project uses xUnit for all tests and Selenium for the browser test.

## Run the tests

Install the .NET 10 SDK and run this command from the repository root. [Download the .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```sh
dotnet test
```

The tests require internet access. Selenium Manager may download Chrome and ChromeDriver on the first run. The cart test opens Chrome in headless mode.

## Test scenarios

- **Category filter.** Compares the filtered product IDs with the IDs expected from the full catalog. [ProductsByCategoryTests.cs](tests/TechShop.Api.Tests/Suites/ProductsByCategoryTests.cs)
- **Authentication.** Requests the current user's profile without a token and checks for `401 Unauthorized`. [AuthTests.cs](tests/TechShop.Api.Tests/Suites/AuthTests.cs)
- **Cart.** Adds a product as a guest and checks its name and quantity in the cart. [CartTests.cs](tests/TechShop.Api.Tests/Suites/CartTests.cs)

The two API tests share an HTTP client. Each test contains its own assertions and JSON response types. [TechShopHttpClient.cs](tests/TechShop.Api.Tests/Support/TechShopHttpClient.cs)

The solution file points to the test project so `dotnet test` works from the repository root. [TechShop.slnx](TechShop.slnx)
