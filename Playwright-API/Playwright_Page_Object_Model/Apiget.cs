
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class Apiget
    {
        [Test]
        public async Task APITest_GetResponse()
        {
            using var playwright = await Playwright.CreateAsync();

            await using var request = await playwright.APIRequest.NewContextAsync();

            // API URL
            string API_URL = "http://localhost:3000/players/1";

            // Send GET request
            var response = await request.GetAsync(API_URL);

            // Display response
            string responseBody = await response.TextAsync();

            TestContext.Out.WriteLine("Status Code: " + response.Status);
            TestContext.Out.WriteLine("Response Body: " + responseBody);

            // Validate status code
            Assert.That(response.Status, Is.EqualTo(200));

            // Validate response body
            Assert.That(responseBody, Does.Contain("Virat Kohli"));
        }
    }
}
