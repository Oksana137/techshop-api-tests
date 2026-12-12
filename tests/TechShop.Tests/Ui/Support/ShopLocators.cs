using OpenQA.Selenium;

namespace TechShop.Tests.Ui.Support;

internal static class ShopLocators
{
    internal static class Catalog
    {
        private const string ProductCard = "main article";
        private const string ProductTitleLink = "h2 a";
        private const string Pagination = "[aria-label='Catalog pages']";

        internal static readonly By Cards = By.CssSelector(ProductCard);
        internal static readonly By CardTitleLink = By.CssSelector(ProductTitleLink);
        internal static readonly By AddInCard = By.CssSelector(".product-card-actions > button");
        internal static readonly By FirstProductLink = By.CssSelector($"{ProductCard} {ProductTitleLink}");
        internal static readonly By SearchInput = By.CssSelector("input[aria-label='Search products']");
        internal static readonly By NextPage = By.CssSelector($"{Pagination} button[aria-label='Next page']");

        internal static By ProductLinkAt(int position) =>
            By.CssSelector($"{ProductCard}:nth-of-type({position}) {ProductTitleLink}");

        internal static By CurrentPage(int pageNumber) =>
            By.CssSelector($"{Pagination} button[aria-label='Page {pageNumber}'][aria-current='page']");

        internal static By NavigationLink(bool useCategory, bool current = false)
        {
            var href = useCategory ? "href^='/category/'" : "href='/'";
            var currentPage = current ? "[aria-current='page']" : "";
            return By.CssSelector($"[aria-label='Product categories'] a[{href}]{currentPage}");
        }
    }

    internal static class ProductDetails
    {
        internal static readonly By Title = By.CssSelector("main h1");
        internal static readonly By AddToCart = By.XPath("//main//button[normalize-space()='Add to Cart']");
        internal static readonly By ViewCart = By.LinkText("View cart");
    }

    internal static class Cart
    {
        internal static readonly By NavigationLink = By.CssSelector("a[href='/cart'][aria-label]");
        internal static readonly By Rows = By.CssSelector("[aria-label='Cart items'] tbody tr");
        internal static readonly By ProductName = By.CssSelector("td:first-child p");
        internal static readonly By EmptyMessage = By.XPath("//main//p[normalize-space()='There are no products in the cart.']");
    }

    internal static class Quantity
    {
        internal static readonly By Increase = CounterControl("button[aria-label='Increase quantity']", "button:last-of-type");
        internal static readonly By Decrease = CounterControl("button[aria-label='Decrease quantity']", "button:first-of-type");
        internal static readonly By Value = CounterControl("output[aria-label='Quantity']", "button:nth-of-type(2)");

        private static By CounterControl(string detailsControl, string sharedControl) => By.CssSelector(
            $"[aria-label='Quantity in cart'] .join > {detailsControl}, " +
            $":is(td.cart-quantity, .product-card-actions) .join > {sharedControl}");
    }
}
