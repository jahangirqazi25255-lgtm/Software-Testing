
using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class ConfirmationPage
    {
        private readonly IPage _page;
        private readonly ILocator _confirmationMessage;

        private readonly string _dataFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "data.json"
        );

        public ConfirmationPage(IPage page)
        {
            _page = page;

            _confirmationMessage = _page.Locator(
                LocatorClass.OrderConfirmation
            );
        }

        // Get Confirmation Message
        public async Task<string> GetConfirmationMessage()
        {
            return await _confirmationMessage.InnerTextAsync();
        }

        // Verify Order Confirmation
        public async Task<bool> VerifyOrderConfirmation()
        {
            var jsonData = JObject.Parse(
                File.ReadAllText(_dataFilePath)
            );

            string expectedMessage =
                jsonData["orderconfirmationtext"]!.ToString();

            string actualMessage =
                await GetConfirmationMessage();

            return actualMessage.Trim() == expectedMessage.Trim();
        }
    }
}
