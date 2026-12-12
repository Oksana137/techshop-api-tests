# TechShop Automated Tests

C# tests for the deployed TechShop application on Render. The project uses xUnit for all tests and Selenium for the cart tests.

## Run the tests

Install the .NET 10 SDK and run the commands below from the repository root. [Download the .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```sh
dotnet test
```

To run only the cart tests, use the following command.

```sh
dotnet test --filter "FullyQualifiedName~CartTests"
```

The tests require internet access. Selenium Manager may download Chrome and ChromeDriver on the first run. The cart tests run Chrome in headless mode.

## Project structure

The solution contains one test project, `tests/TechShop.Tests`. The `Api` folder contains HTTP tests and their shared client in `Api/Support`. The `Ui` folder contains the Selenium cart tests and their browser fixture.

Shared Selenium locators live in `Ui/Support/ShopLocators.cs`. The catalog locators cover category links and pagination. The quantity locators work with the controls on product cards, product details, and cart rows.

The fixture opens Chrome once for the cart test class and closes it after all cart cases finish. Each case opens the catalog before running and clears the test browser's cookies and storage afterward. Keep each cart test body at or below 12 nonblank lines so it reads as a user scenario.

## Test scenarios

- **Category filter.** Compares the filtered product IDs with the IDs expected from the full catalog. [ProductsByCategoryTests.cs](tests/TechShop.Tests/Api/ProductsByCategoryTests.cs)
- **Authentication.** Requests the current user's profile without a token and checks for `401 Unauthorized`. [AuthTests.cs](tests/TechShop.Tests/Api/AuthTests.cs)
- **Cart.** Six guest cases cover adding from the main catalog and a category, increasing quantity on the product details page, keeping a search result in the cart after refreshing, adding different products from two catalog pages, and removing the last unit. [CartTests.cs](tests/TechShop.Tests/Ui/CartTests.cs)
