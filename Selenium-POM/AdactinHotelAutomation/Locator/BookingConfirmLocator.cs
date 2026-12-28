using OpenQA.Selenium;

namespace HotelAutomation.Locator
{
    public class BookingConfirmLocator
    {
        public static By LogoutButton = By.Id("logout");

        // TC-114: Order Number Locator
        public static By OrderNumber = By.Id("order_no");

        // TC-115: My Itinerary Button
        public static By MyItineraryButton = By.Id("my_itinerary");
    }
}