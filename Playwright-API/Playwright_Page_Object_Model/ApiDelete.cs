
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class ApiDelete
    {
        [Test]
        public async Task APITest_DeleteResponse()
        {
            var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            // API URL
            string API_URL = "http://localhost:3000/players/1";

            // Validate the Delete response
            var response = await page.APIRequest.DeleteAsync(API_URL);

            // Response validation with status code
            Assert.That(response.Status, Is.EqualTo(200));

            string responseBody = await response.TextAsync();

            // Display response body
            TestContext.Out.WriteLine(responseBody);

            // Verify player is deleted
            var getResponse = await page.APIRequest.GetAsync(API_URL);

            Assert.That(getResponse.Status, Is.EqualTo(404));

            await page.CloseAsync();
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}
