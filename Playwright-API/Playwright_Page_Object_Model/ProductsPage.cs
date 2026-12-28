
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class ProductsPage
    {
        private readonly IPage _page;

        private readonly ILocator _product1;
        private readonly ILocator _product2;
        private readonly ILocator _product3;
        private readonly ILocator _cartLink;

        public ProductsPage(IPage page)
        {
            _page = page;

            _product1 = _page.Locator(LocatorClass.Product1);
            _product2 = _page.Locator(LocatorClass.Product2);
            _product3 = _page.Locator(LocatorClass.Product3);

            _cartLink = _page.Locator(LocatorClass.CartLink);
        }

        // Verify Products Page
        public async Task<string> GetPageTitle()
        {
            return await _page.Locator(
                LocatorClass.ExpectedProductText
            ).InnerTextAsync();
        }

        // Add Three Products To Cart
        public async Task AddProductsToCart()
        {
            await _product1.ClickAsync();
            await _product2.ClickAsync();
            await _product3.ClickAsync();
        }

        // Open Shopping Cart
        public async Task OpenCart()
        {
            await _cartLink.ClickAsync();
        }
    }
}
