
using OpenQA.Selenium;

namespace HotelAutomation.Locator
{
    public class SearchHotelLocator
    {
        // Search Hotel Page Locators

        public static By Location =
            By.XPath("//select[@id='location']");

        public static By Hotels =
            By.XPath("//select[@id='hotels']");

        public static By RoomType =
            By.XPath("//select[@id='room_type']");

        public static By NumberOfRooms =
            By.XPath("//select[@id='room_nos']");

        public static By CheckInDate =
            By.XPath("//input[@id='datepick_in']");

        public static By CheckOutDate =
            By.XPath("//input[@id='datepick_out']");

        public static By AdultsPerRoom =
            By.XPath("//select[@id='adult_room']");

        public static By ChildrenPerRoom =
            By.XPath("//select[@id='child_room']");

        public static By SearchButton =
            By.XPath("//input[@id='Submit']");

        public static By ResetButton =
            By.XPath("//input[@id='Reset']");
    }
}
