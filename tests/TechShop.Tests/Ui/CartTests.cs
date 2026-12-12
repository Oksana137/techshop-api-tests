using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TechShop.Tests.Ui.Support;
using Xunit;

namespace TechShop.Tests.Ui;

public sealed class CartTests : IClassFixture<CartBrowserFixture>, IDisposable
{
    private readonly IWebDriver browser;
    private readonly WebDriverWait wait;

    public CartTests(CartBrowserFixture fixture)
    {
        browser = fixture.Browser;
        wait = new WebDriverWait(browser, TimeSpan.FromSeconds(60));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        browser.Navigate().GoToUrl("https://final-project-p09q.onrender.com/");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AddFromCatalog_ShowsTheSelectedProduct(bool useCategory)
    {
        WaitForReady(ShopLocators.Catalog.NavigationLink(useCategory)).Click();
        WaitForReady(ShopLocators.Catalog.NavigationLink(useCategory, current: true));
        var productName = AddFirstCatalogProduct();
        OpenCart();
        AssertCartItems((productName, "1"));
    }

    [Fact]
    public void AddFromProductDetails_ThenIncrease_ShowsTwoUnitsInOneRow()
    {
        WaitForReady(ShopLocators.Catalog.FirstProductLink).Click();
        var addButton = WaitForReady(ShopLocators.ProductDetails.AddToCart);
        var productName = browser.FindElement(ShopLocators.ProductDetails.Title).Text;
        addButton.Click();
        WaitForReady(ShopLocators.Quantity.Increase).Click();
        WaitForReady(ShopLocators.ProductDetails.ViewCart).Click();
        AssertCartItems((productName, "2"));
    }

    [Fact]
    public void AddFromSearchResults_KeepsTheProductAfterRefresh()
    {
        var productName = WaitForReady(ShopLocators.Catalog.ProductLinkAt(2)).Text;
        WaitForReady(ShopLocators.Catalog.SearchInput).SendKeys(productName);
        wait.Until(driver => driver.FindElement(ShopLocators.Catalog.FirstProductLink).Text == productName);
        Assert.Equal(productName, AddFirstCatalogProduct());
        OpenCart();
        AssertCartItems((productName, "1"));
        browser.Navigate().Refresh();
        AssertCartItems((productName, "1"));
    }

    [Fact]
    public void AddFromTwoCatalogPages_KeepsBothProductsInSeparateRows()
    {
        var firstProduct = AddFirstCatalogProduct();
        WaitForReady(ShopLocators.Catalog.NextPage).Click();
        WaitForReady(ShopLocators.Catalog.CurrentPage(2));
        var secondProduct = AddFirstCatalogProduct();
        Assert.NotEqual(firstProduct, secondProduct);
        OpenCart();
        AssertCartItems((firstProduct, "1"), (secondProduct, "1"));
    }

    [Fact]
    public void AddThenRemoveLastUnit_ShowsAnEmptyCart()
    {
        var productName = AddFirstCatalogProduct();
        OpenCart();
        AssertCartItems((productName, "1"));
        WaitForReady(ShopLocators.Quantity.Decrease).Click();
        WaitForReady(ShopLocators.Cart.EmptyMessage);
        Assert.Empty(browser.FindElements(ShopLocators.Cart.Rows));
    }

    public void Dispose()
    {
        ((IJavaScriptExecutor)browser).ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
        browser.Manage().Cookies.DeleteAllCookies();
    }

    private IWebElement WaitForReady(By locator) => wait.Until(driver =>
    {
        var element = driver.FindElement(locator);
        return element.Displayed && element.Enabled ? element : null;
    })!;

    private void OpenCart() => WaitForReady(ShopLocators.Cart.NavigationLink).Click();

    private string AddFirstCatalogProduct()
    {
        var product = wait.Until(driver =>
        {
            foreach (var card in driver.FindElements(ShopLocators.Catalog.Cards))
            {
                var addButton = card.FindElements(ShopLocators.Catalog.AddInCard)
                    .FirstOrDefault(button => button.Displayed && button.Enabled);

                if (addButton is not null)
                {
                    return new { Name = card.FindElement(ShopLocators.Catalog.CardTitleLink).Text, AddButton = addButton };
                }
            }

            return null;
        })!;

        product.AddButton.Click();
        return product.Name;
    }

    private void AssertCartItems(params (string Name, string Quantity)[] expected)
    {
        var actual = wait.Until(driver =>
        {
            var rows = driver.FindElements(ShopLocators.Cart.Rows);
            return rows.Count == 0 ? null : rows.Select(row => (
                Name: row.FindElement(ShopLocators.Cart.ProductName).Text,
                Quantity: row.FindElement(ShopLocators.Quantity.Value).Text)).ToArray();
        })!;

        Assert.Equal(expected.OrderBy(item => item.Name, StringComparer.Ordinal),
            actual.OrderBy(item => item.Name, StringComparer.Ordinal));
    }
}
