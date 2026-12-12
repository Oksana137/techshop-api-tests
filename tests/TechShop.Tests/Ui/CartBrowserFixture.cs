using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace TechShop.Tests.Ui;

public sealed class CartBrowserFixture : IDisposable
{
    public CartBrowserFixture()
    {
        var options = new ChromeOptions { PageLoadStrategy = PageLoadStrategy.Eager };
        options.AddArgument("--headless");
        options.AddArgument("--window-size=1440,900");
        Browser = new ChromeDriver(options);
    }

    internal IWebDriver Browser { get; }

    public void Dispose() => Browser.Dispose();
}
