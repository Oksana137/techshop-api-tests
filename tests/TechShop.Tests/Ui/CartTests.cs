using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace TechShop.Tests.Ui;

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
        var productCards = By.CssSelector("main article");
        var addButtonInCard = By.CssSelector(".product-card-actions > button");
        var product = wait.Until(driver =>
        {
            foreach (var card in driver.FindElements(productCards))
            {
                var addButton = card.FindElements(addButtonInCard)
                    .FirstOrDefault(button => button.Displayed && button.Enabled);

                if (addButton is not null)
                {
                    return new { Card = card, AddButton = addButton };
                }
            }

            return null;
        })!;

        var productName = product.Card.FindElement(By.CssSelector("h2 a")).Text;
        product.AddButton.Click();
        browser.FindElement(By.CssSelector("a[href='/cart']")).Click();

        var cartRows = By.CssSelector("[aria-label='Cart items'] tbody tr");
        var rows = wait.Until(driver =>
        {
            var matchingRows = driver.FindElements(cartRows);
            return matchingRows.Count > 0 ? matchingRows : null;
        })!;
        var cartRow = Assert.Single(rows);
        Assert.Equal(productName, cartRow.FindElement(By.CssSelector("td:first-child p")).Text);
        var quantity = cartRow.FindElement(By.CssSelector("td.cart-quantity .join > button:nth-of-type(2)"));
        Assert.Equal("1", quantity.Text);
    }
}
