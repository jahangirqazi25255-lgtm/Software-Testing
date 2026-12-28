
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class OverviewPage
    {
        private readonly IPage _page;
        private readonly ILocator _finishButton;

        public OverviewPage(IPage page)
        {
            _page = page;

            _finishButton = _page.Locator("[data-test='finish']");
        }

        // Verify Checkout Overview Page
        public async Task<string> GetPageTitle()
        {
            return await _page.Locator(
                LocatorClass.ExpectedProductText
            ).InnerTextAsync();
        }

        // Finish Order
        public async Task FinishOrder()
        {
            await _finishButton.ClickAsync();
        }
    }
}
