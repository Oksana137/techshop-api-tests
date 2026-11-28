# TechShop API Tests

Functional HTTP tests in C# with .NET 10 and xUnit. The tests exercise the Express and PostgreSQL backend of [TechShop](https://github.com/Oksana137/final-project) through `HttpClient`.

## Run on Render

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and use a GitHub account with access to this repository. Then run:

```sh
git clone https://github.com/Oksana137/techshop-api-tests.git
cd techshop-api-tests
TECHSHOP_API_URL=https://final-project-1tn9.onrender.com \
  dotnet test --configuration Release --filter 'Mode=Smoke'
```

The smoke tests read the catalog and check that unauthenticated requests to protected endpoints return `401`. They require no account.

## Run the full suite locally

From the repository root, run `./scripts/test-local.sh`. The script needs the .NET 10 SDK, Bash, Git, curl, Node.js with npm, and PostgreSQL server tools on `PATH` (`initdb`, `pg_ctl`, `createdb`). It was verified with Node.js 20 and PostgreSQL 15. On macOS with Homebrew PostgreSQL 15, add the tools to your path with:

```sh
export PATH="$(brew --prefix postgresql@15)/bin:$PATH"
./scripts/test-local.sh
```

The script checks out the same TechShop revision used for the OpenAPI contract, starts a temporary PostgreSQL instance, seeds the demo catalog, and runs the real backend on a free local port. It shuts down the backend and database and removes the temporary checkout on exit. Each scenario that needs an account creates its own test customer.

For a seeded backend you already have running locally, use `TECHSHOP_API_URL=http://localhost:3000 dotnet test --configuration Release`. This uses that backend's database, so use a disposable one for the tests that create accounts and orders. Select one suite with `./scripts/test-local.sh --filter 'Suite=Orders'`.

## Files to review

| Suite | What it checks |
| --- | --- |
| [Products](tests/TechShop.Api.Tests/Suites/ProductsTests.cs) | Catalog fields, matching product details, and `404` for non-positive IDs |
| [Categories](tests/TechShop.Api.Tests/Suites/CategoriesTests.cs) | List and detail consistency, and `404` for an absent category |
| [ProductsByCategory](tests/TechShop.Api.Tests/Suites/ProductsByCategoryTests.cs) | Exact set of product IDs returned by the category filter |
| [Auth](tests/TechShop.Api.Tests/Suites/AuthTests.cs) | Registration, login, current profile, duplicate email, and missing credentials |
| [Orders](tests/TechShop.Api.Tests/Suites/OrdersTests.cs) | A repeated checkout creates one order, order details include the submitted quantity, and an empty cart creates no order |
| [Users](tests/TechShop.Api.Tests/Suites/UsersTests.cs) | The user list requires administrator access |

The [OpenAPI 3.1 specification](docs/openapi.yaml) describes the request and response shapes for the 24 JSON operations and the image routes. It covers more routes than the automated suite, including administrator write operations. The shared [HTTP client](tests/TechShop.Api.Tests/Support/TechShopApi.cs) supplies the API URL and the raw JWT header. [API assertions](tests/TechShop.Api.Tests/Support/ApiAssertions.cs) check HTTP status, content type, and error messages. Each suite asserts its own expected response values.
