
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class ApiPost
    {
        [Test]
        public async Task APITest_PostResponse()
        {
            var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            // API URL
            string API_URL = "http://localhost:3000/players";

            // Validate the Post response
            var response = await page.APIRequest.PostAsync(
                API_URL,
                new APIRequestContextOptions
                {
                    DataObject = new
                    {
                        id = 26,
                        name = "Shaheen Afridi",
                        sport = "Cricket"
                    }
                });

            // Response validation with status code
            Assert.That(response.Status, Is.EqualTo(201));

            string responseBody = await response.TextAsync();

            // Response validation
            Assert.That(responseBody, Does.Contain("Shaheen Afridi"));

            await page.CloseAsync();
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}
