# TechShop Automated Tests

Three C# tests for the deployed TechShop application on Render. The project uses xUnit for all tests and Selenium for the browser test.

## Run the tests

Install the .NET 10 SDK and run the commands below from the repository root. [Download the .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```sh
dotnet test
```

To run only the cart test, use the following command.

```sh
dotnet test --filter "FullyQualifiedName~CartTests"
```

The tests require internet access. Selenium Manager may download Chrome and ChromeDriver on the first run. The cart test opens Chrome in headless mode.

## Project structure

The solution contains one test project, `tests/TechShop.Tests`. The `Api` folder contains HTTP tests and their shared client in `Api/Support`. The `Ui` folder contains the Selenium cart test.

## Test scenarios

- **Category filter.** Compares the filtered product IDs with the IDs expected from the full catalog. [ProductsByCategoryTests.cs](tests/TechShop.Tests/Api/ProductsByCategoryTests.cs)
- **Authentication.** Requests the current user's profile without a token and checks for `401 Unauthorized`. [AuthTests.cs](tests/TechShop.Tests/Api/AuthTests.cs)
- **Cart.** Adds a product as a guest and verifies that the cart contains one row with the selected product and a quantity of one. [CartTests.cs](tests/TechShop.Tests/Ui/CartTests.cs)
