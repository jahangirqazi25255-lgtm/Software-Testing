
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    [TestFixture]
    [NonParallelizable]
    public class Tests
    {
        private IPlaywright _playwright = null!;
        private IBrowser _browser = null!;
        private IPage _page = null!;

        private LoginPage _loginPage = null!;
        private ProductsPage _productsPage = null!;
        private CheckoutPage _checkoutPage = null!;
        private OverviewPage _overviewPage = null!;
        private ConfirmationPage _confirmationPage = null!;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = await _playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                }
            );

            _page = await _browser.NewPageAsync();

            _loginPage = new LoginPage(_page);
            _productsPage = new ProductsPage(_page);
            _checkoutPage = new CheckoutPage(_page);
            _overviewPage = new OverviewPage(_page);
            _confirmationPage = new ConfirmationPage(_page);
        }

        // Test 01 - Valid Login
        [Test]
        public async Task Test01_ValidLogin()
        {
            await _loginPage.NavigateToURL();

            await _loginPage.ValidLogin();

            string pageTitle = await _productsPage.GetPageTitle();

            Assert.That(pageTitle, Is.EqualTo("Products"));
        }

        // Test 02 - Invalid Login
        [Test]
        public async Task Test02_InvalidLogin()
        {
            await _loginPage.NavigateToURL();

            await _loginPage.InvalidLogin();

            string errorMessage =
                await _loginPage.GetErrorMessage();

            Assert.That(
                errorMessage,
                Does.Contain("Username and password do not match")
            );
        }

        // Test 03 - Complete Order
        [Test]
        public async Task Test03_CompleteOrder()
        {
            // Step 1 - Login
            await _loginPage.NavigateToURL();
            await _loginPage.ValidLogin();

            // Step 2 - Verify Products Page
            string productTitle =
                await _productsPage.GetPageTitle();

            Assert.That(productTitle, Is.EqualTo("Products"));

            // Step 3 - Add Three Products
            await _productsPage.AddProductsToCart();

            // Step 4 - Open Cart
            await _productsPage.OpenCart();

            // Step 5 - Verify Cart Contains Three Products
            string cartItemCount = await _page
      .Locator(".shopping_cart_badge")
      .InnerTextAsync();

            Assert.That(cartItemCount, Is.EqualTo("3"));

            // Step 6 - Start Checkout
            await _checkoutPage.ClickCheckout();

            // Step 7 - Enter Customer Information
            await _checkoutPage.EnterShippingInformation();

            // Step 8 - Continue To Overview
            await _checkoutPage.ContinueCheckout();

            // Step 9 - Verify Overview Page
            string overviewTitle =
                await _overviewPage.GetPageTitle();

            Assert.That(
                overviewTitle,
                Is.EqualTo("Checkout: Overview")
            );

            // Step 10 - Finish Order
            await _overviewPage.FinishOrder();

            // Step 11 - Verify Order Confirmation
            bool confirmationResult =
                await _confirmationPage.VerifyOrderConfirmation();

            Assert.That(confirmationResult, Is.True);
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_browser != null)
            {
                await _browser.CloseAsync();
            }

            _playwright?.Dispose();
        }
    }
}
