
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class ApiPatch
    {
        [Test]
        public async Task APITest_PatchResponse()
        {
            using var playwright = await Playwright.CreateAsync();

            await using var request = await playwright.APIRequest.NewContextAsync();

            // API URL
            string API_URL = "http://localhost:3000/players/1";

            // Send PATCH request
            var response = await request.PatchAsync(
                API_URL,
                new APIRequestContextOptions
                {
                    DataObject = new
                    {
                        name = "Virat Kohli PATCH Updated"
                    }
                });

            // Display response
            string responseBody = await response.TextAsync();

            TestContext.Out.WriteLine("Status Code: " + response.Status);
            TestContext.Out.WriteLine("Response Body: " + responseBody);

            // Validate status code
            Assert.That(response.Status, Is.EqualTo(200));

            // Validate updated data
            Assert.That(responseBody, Does.Contain("Virat Kohli PATCH Updated"));
        }
    }
}
