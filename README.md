# TechShop API Tests

Three functional API tests in C# with .NET 10 and xUnit. The tests send HTTP requests to the [TechShop backend](https://github.com/Oksana137/final-project).

## Tests to review

| File | Expected result |
| --- | --- |
| [ProductsByCategoryTests.cs](tests/TechShop.Api.Tests/Suites/ProductsByCategoryTests.cs) | The category filter returns exactly the matching products. |
| [OrdersTests.cs](tests/TechShop.Api.Tests/Suites/OrdersTests.cs) | Repeating checkout with the same key returns the original order. Its details match the request, and the order history contains one entry. |
| [AuthTests.cs](tests/TechShop.Api.Tests/Suites/AuthTests.cs) | Registering the same email twice returns `409 Conflict` and a duplicate-email message. |

## Run the three tests locally

Clone the repository using a GitHub account with access.

```sh
git clone https://github.com/Oksana137/techshop-api-tests.git
cd techshop-api-tests
```

Run `./scripts/test-local.sh` from the repository root. It needs the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), Bash, Git, curl, Node.js with npm, and PostgreSQL tools on `PATH` (`initdb`, `pg_ctl`, `createdb`). The setup was verified with Node.js 20 and PostgreSQL 15. On macOS with Homebrew PostgreSQL 15, add its tools to your path:

```sh
export PATH="$(brew --prefix postgresql@15)/bin:$PATH"
./scripts/test-local.sh
```

The script starts the TechShop backend and a temporary PostgreSQL database with demo data. It runs all three tests and cleans up on exit. The registration and checkout tests each create a test customer.

## Run the category filter test on Render

This test only reads the catalog. It requires the .NET 10 SDK and no TechShop account.

```sh
TECHSHOP_API_URL=https://final-project-1tn9.onrender.com \
  dotnet test --configuration Release --filter 'Mode=Smoke'
```

The [OpenAPI specification](docs/openapi.yaml) documents the TechShop API. The shared [API assertions](tests/TechShop.Api.Tests/Support/ApiAssertions.cs) check the HTTP status and read the JSON response. Each test checks its own expected values.
