
using OpenQA.Selenium;

namespace HotelAutomation.Locator
{
    public class BookHotelLocator
    {
        // Booking Form Locators
        public static By FirstName = By.Id("first_name");
        public static By LastName = By.Id("last_name");
        public static By BillingAddress = By.Id("address");
        public static By CreditCardNumber = By.Id("cc_num");
        public static By CreditCardType = By.Id("cc_type");
        public static By ExpiryMonth = By.Id("cc_exp_month");
        public static By ExpiryYear = By.Id("cc_exp_year");
        public static By CVV = By.Id("cc_cvv");

        // Booking Buttons
        public static By BookNowButton = By.Id("book_now");
        public static By CancelButton = By.Id("cancel");

        // TC-110: Price Locators
        public static By TotalPrice = By.Id("total_price_dis");
        public static By GST = By.Id("gst_dis");
        public static By FinalBilledPrice = By.Id("final_price_dis");

        // TC-110: Additional Price Details
        public static By RoomCount = By.Id("room_num_dis");
        public static By PricePerNight = By.Id("price_night_dis");
        public static By TotalDays = By.Id("total_days_dis");

        // TC-111: Hotel Details Locators
        public static By HotelName = By.Id("hotel_name_dis");
        public static By Location = By.Id("location_dis");
        public static By RoomType = By.Id("room_type_dis");
    }
}
