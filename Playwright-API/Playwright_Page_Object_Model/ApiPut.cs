
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class ApiPut
    {
        [Test]
        public async Task APITest_PutResponse()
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

            // Validate the Put response
            var response = await page.APIRequest.PutAsync(
                API_URL,
                new APIRequestContextOptions
                {
                    DataObject = new
                    {
                        id = 1,
                        name = "Virat Kohli Updated",
                        sport = "Cricket"
                    }
                });

            // Response validation with status code
            Assert.That(response.Status, Is.EqualTo(200));

            string responseBody = await response.TextAsync();

            // Response validation
            Assert.That(responseBody, Does.Contain("Virat Kohli Updated"));

            await page.CloseAsync();
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}
