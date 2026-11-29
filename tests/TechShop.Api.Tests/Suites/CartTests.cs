using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace TechShop.Api.Tests.Suites;

public sealed class CartTests
{
    [Fact]
    public void AddProduct_ShowsTheSelectedProductInTheCart()
    {
        var options = new ChromeOptions { PageLoadStrategy = PageLoadStrategy.Eager };
        options.AddArgument("--headless");
        options.AddArgument("--window-size=1440,900");
        using var browser = new ChromeDriver(options);
        var wait = new WebDriverWait(browser, TimeSpan.FromSeconds(60));

        browser.Navigate().GoToUrl("https://final-project-p09q.onrender.com/");
        var productCard = wait.Until(driver => driver.FindElement(By.CssSelector("main article")));
        var productName = productCard.FindElement(By.CssSelector("h2 a")).Text;

        productCard.FindElement(By.XPath(".//button[normalize-space()='Add to Cart']")).Click();
        browser.FindElement(By.CssSelector("a[href='/cart']")).Click();

        var cartRows = By.CssSelector("[aria-label='Cart items'] tbody tr");
        wait.Until(driver => driver.FindElements(cartRows).Count > 0);
        var cartRow = Assert.Single(browser.FindElements(cartRows));
        Assert.Equal(productName, cartRow.FindElement(By.CssSelector("td:first-child p")).Text);
        Assert.Equal("1 item", browser.FindElement(By.CssSelector("main [aria-live='polite']")).Text);
    }
}
