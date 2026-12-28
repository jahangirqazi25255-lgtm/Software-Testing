
using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class CheckoutPage
    {
        private readonly IPage _page;

        private readonly ILocator _checkoutButton;
        private readonly ILocator _firstName;
        private readonly ILocator _lastName;
        private readonly ILocator _zipcode;
        private readonly ILocator _continueButton;

        private readonly string _dataFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "data.json"
        );

        public CheckoutPage(IPage page)
        {
            _page = page;

            _checkoutButton = _page.Locator("[data-test='checkout']");
            _firstName = _page.Locator("[data-test='firstName']");
            _lastName = _page.Locator("[data-test='lastName']");
            _zipcode = _page.Locator("[data-test='postalCode']");
            _continueButton = _page.Locator("[data-test='continue']");
        }

        // Click Checkout
        public async Task ClickCheckout()
        {
            await _checkoutButton.ClickAsync();
        }

        // Enter Customer Information
        public async Task EnterShippingInformation()
        {
            var jsonData = JObject.Parse(
                File.ReadAllText(_dataFilePath)
            );

            string firstName = jsonData["firstname"]!.ToString();
            string lastName = jsonData["lastname"]!.ToString();
            string zipcode = jsonData["zipcode"]!.ToString();

            await _firstName.FillAsync(firstName);
            await _lastName.FillAsync(lastName);
            await _zipcode.FillAsync(zipcode);
        }

        // Click Continue
        public async Task ContinueCheckout()
        {
            await _continueButton.ClickAsync();
        }
    }
}
