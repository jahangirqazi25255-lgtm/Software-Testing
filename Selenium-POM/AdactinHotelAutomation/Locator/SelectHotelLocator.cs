
using OpenQA.Selenium;

namespace HotelAutomation.Locator
{
    public class SelectHotelLocator
    {
        // Select Hotel Page Locators

        public static By Location =
            By.Id("location_0");

        public static By CheckInDate =
            By.Id("arr_date_0");

        public static By CheckOutDate =
            By.Id("dep_date_0");

        public static By RoomCount =
            By.Id("rooms_0");

        public static By RoomType =
            By.Id("room_type_0");

        // TC-108: Price Locators

        public static By PricePerNight =
            By.Id("price_night_0");

        public static By TotalPrice =
            By.Id("total_price_0");

        public static By HotelRadioButton =
            By.XPath("//input[@type='radio' and @name='radiobutton_0']");

        public static By ContinueButton =
            By.XPath("//input[@id='continue']");

        public static By CancelButton =
            By.XPath("//input[@id='cancel']");
    }
}
