
using OpenQA.Selenium;

namespace HotelAutomation.Locator
{
    public class ItineraryLocator
    {
        // Booked Itinerary Heading
        public static By PageHeading =
            By.XPath("//*[contains(text(),'Booked Itinerary')]");

        // TC-117: Search Order ID
        public static By SearchOrderIdInput =
            By.Id("order_id_text");

        public static By SearchOrderIdButton =
            By.Id("search_hotel_id");

        // Find exact booking row using Order ID
        public static By BookingRow(string orderId)
        {
            return By.XPath(
                "//tr[.//input[starts-with(@id,'order_id_') and @value='"
                + orderId + "']]");
        }
    }
}
