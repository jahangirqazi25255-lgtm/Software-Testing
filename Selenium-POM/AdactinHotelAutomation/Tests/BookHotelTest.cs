
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Pages;
using System;
using Allure.NUnit;
using Allure.NUnit.Attributes;

namespace HotelAutomation.Tests
{
    [AllureNUnit]
    [AllureFeature("Book Hotel")]
    public class BookHotelTest : BaseClass
    {
        [Test]
        [AllureStory("Booking Form Verification")]
        [AllureDescription("Verify that the booking form accepts and displays the entered guest details, address, and payment information correctly.")]
        public void VerifyBookHotel()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney", "Hotel Creek", "Standard",
                "1 - One", "01/11/2026", "02/11/2026",
                "2 - Two", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            BookHotelPage booking = new BookHotelPage();

            booking.FillBookingDetails(
                "Jahangir", "Ahmed", "Karachi Pakistan",
                "4111111111111111", "VISA",
                "December", "2027", "123");

            Assert.That(booking.GetFirstName(), Is.EqualTo("Jahangir"));
            Assert.That(booking.GetLastName(), Is.EqualTo("Ahmed"));
            Assert.That(booking.GetAddress(), Is.EqualTo("Karachi Pakistan"));
            Assert.That(booking.GetCardType(), Is.EqualTo("VISA"));
            Assert.That(booking.GetExpiryMonth(), Is.EqualTo("December"));
            Assert.That(booking.GetExpiryYear(), Is.EqualTo("2027"));
            Assert.That(booking.GetCreditCardNumber(), Is.EqualTo("4111111111111111"));
            Assert.That(booking.GetCVV(), Is.EqualTo("123"));

            Console.WriteLine("Booking Form Verified Successfully!");
        }

        // TC-109: Verify Logout After Booking
        [Test]
        [AllureStory("Logout After Booking")]
        [AllureDescription("Verify that the user can successfully log out after completing a hotel booking.")]
        public void VerifyLogoutAfterBooking()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney", "Hotel Creek", "Standard",
                "2 - Two", "01/11/2026", "02/11/2026",
                "1 - One", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            BookHotelPage booking = new BookHotelPage();

            booking.FillBookingDetails(
                "Jahangir", "Ahmed", "Karachi Pakistan",
                "4111111111111111", "VISA",
                "December", "2027", "123");

            booking.ClickBookNow();
            booking.WaitForBookingConfirmation();

            Console.WriteLine("Booking Confirmation Page Opened!");

            BookingConfirmPage confirmation = new BookingConfirmPage();
            confirmation.ClickLogout();

            wait.Until(driver => driver.Url.Contains("Logout"));

            Assert.That(
                driverUrlContainsLogout(),
                Is.True,
                "Logout verification failed!");

            Console.WriteLine("TC-109: Logout Successful!");
        }

        // TC-110: Verify Total Price With GST
        [Test]
        [AllureStory("Total Price and GST Calculation")]
        [AllureDescription("Verify room count, price per night, total days, total price, 10 percent GST, and final billed price against the expected values.")]
        public void VerifyTotalPriceWithGST()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney", "Hotel Creek", "Standard",
                "2 - Two", "01/11/2026", "02/11/2026",
                "1 - One", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            BookHotelPage booking = new BookHotelPage();

            string actualRoomCount = booking.GetRoomCount();
            decimal actualPricePerNight = booking.GetPricePerNight();
            string actualTotalDays = booking.GetTotalDays();

            decimal actualTotalPrice = booking.GetTotalPrice();
            decimal actualGST = booking.GetGST();
            decimal actualFinalPrice = booking.GetFinalBilledPrice();

            decimal expectedPricePerNight = 125m;
            decimal expectedTotalPrice = 125m * 2 * 1;
            decimal expectedGST = expectedTotalPrice * 0.10m;
            decimal expectedFinalPrice = expectedTotalPrice + expectedGST;

            Console.WriteLine("TC-110 Booking and Price Verification");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Actual Room Count: " + actualRoomCount);
            Console.WriteLine("Actual Price Per Night: AUD " + actualPricePerNight);
            Console.WriteLine("Actual Total Days: " + actualTotalDays);
            Console.WriteLine("Expected Total Price: AUD " + expectedTotalPrice);
            Console.WriteLine("Actual Total Price: AUD " + actualTotalPrice);
            Console.WriteLine("Expected GST: AUD " + expectedGST);
            Console.WriteLine("Actual GST: AUD " + actualGST);
            Console.WriteLine("Expected Final Price: AUD " + expectedFinalPrice);
            Console.WriteLine("Actual Final Price: AUD " + actualFinalPrice);

            Assert.Multiple(() =>
            {
                Assert.That(actualRoomCount, Is.EqualTo("2 Room(s)"));
                Assert.That(actualPricePerNight, Is.EqualTo(expectedPricePerNight));
                Assert.That(actualTotalDays, Is.EqualTo("1 Day(s)"));
                Assert.That(actualTotalPrice, Is.EqualTo(expectedTotalPrice));
                Assert.That(actualGST, Is.EqualTo(expectedGST));
                Assert.That(actualFinalPrice, Is.EqualTo(expectedFinalPrice));
            });
        }

        // TC-111: Verify Booking Details
        [Test]
        [AllureStory("Booking Details Verification")]
        [AllureDescription("Verify hotel name, location, room type, total days, and price per night on the Book Hotel page.")]
        public void VerifyBookingDetailsOnBookHotelPage()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney", "Hotel Creek", "Standard",
                "2 - Two", "01/11/2026", "02/11/2026",
                "1 - One", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            BookHotelPage booking = new BookHotelPage();

            string actualHotelName = booking.GetHotelName();
            string actualLocation = booking.GetLocation();
            string actualRoomType = booking.GetRoomType();
            string actualTotalDays = booking.GetTotalDays();
            decimal actualPricePerNight = booking.GetPricePerNight();

            Console.WriteLine("TC-111: Booking Details Verification");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Hotel Name: " + actualHotelName);
            Console.WriteLine("Location: " + actualLocation);
            Console.WriteLine("Room Type: " + actualRoomType);
            Console.WriteLine("Total Days: " + actualTotalDays);
            Console.WriteLine("Price Per Night: AUD " + actualPricePerNight);

            Assert.Multiple(() =>
            {
                Assert.That(actualHotelName, Is.EqualTo("Hotel Creek"));
                Assert.That(actualLocation, Is.EqualTo("Sydney"));
                Assert.That(actualRoomType, Is.EqualTo("Standard"));
                Assert.That(actualTotalDays, Is.EqualTo("1 Day(s)"));
                Assert.That(actualPricePerNight, Is.EqualTo(125m));
            });

            Console.WriteLine("TC-111: All Booking Details Verified!");
        }

        // TC-112: Verify Final Billed Price With 10% GST
        [Test]
        [AllureStory("Final Billed Price Verification")]
        [AllureDescription("Verify GST is 10 percent of total price and final billed price equals total price plus GST. Also compare against the instructor's expected value.")]
        public void VerifyFinalBilledPriceWithGST()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney", "Hotel Creek", "Standard",
                "2 - Two", "01/11/2026", "02/11/2026",
                "1 - One", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            BookHotelPage booking = new BookHotelPage();

            decimal actualTotalPrice = booking.GetTotalPrice();
            decimal actualGST = booking.GetGST();
            decimal actualFinalPrice = booking.GetFinalBilledPrice();

            decimal expectedGST = actualTotalPrice * 0.10m;
            decimal expectedFinalPrice = actualTotalPrice + expectedGST;
            decimal instructorExpectedFinalPrice = 137.5m;

            Console.WriteLine("TC-112: Final Billed Price Verification");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Actual Total Price: AUD " + actualTotalPrice);
            Console.WriteLine("Expected GST (10%): AUD " + expectedGST);
            Console.WriteLine("Actual GST: AUD " + actualGST);
            Console.WriteLine("Calculated Final Price: AUD " + expectedFinalPrice);
            Console.WriteLine("Actual Final Billed Price: AUD " + actualFinalPrice);
            Console.WriteLine("Instructor Expected Final Price: AUD " +
                              instructorExpectedFinalPrice);

            Assert.Multiple(() =>
            {
                Assert.That(actualGST, Is.EqualTo(expectedGST),
                    "TC-112: GST should be 10% of Total Price.");

                Assert.That(actualFinalPrice, Is.EqualTo(expectedFinalPrice),
                    "TC-112: Final Billed Price should equal Total Price + GST.");

                Assert.That(actualFinalPrice, Is.EqualTo(instructorExpectedFinalPrice),
                    "TC-112: Actual Final Billed Price does not match instructor's expected value of AUD 137.50.");
            });

            Console.WriteLine("TC-112: Final Billed Price Verification Completed!");
        }

        // TC-113: Verify All Selected Data on Book Hotel Page
        [Test]
        [AllureStory("Complete Booking Data Verification")]
        [AllureDescription("Verify all selected booking details including hotel, location, room type, room count, duration, price, GST, and final billed price.")]
        public void VerifyAllBookingDataOnBookHotelPage()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney", "Hotel Creek", "Standard",
                "2 - Two", "01/11/2026", "02/11/2026",
                "1 - One", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            BookHotelPage booking = new BookHotelPage();

            string actualHotelName = booking.GetHotelName();
            string actualLocation = booking.GetLocation();
            string actualRoomType = booking.GetRoomType();
            string actualRoomCount = booking.GetRoomCount();
            string actualTotalDays = booking.GetTotalDays();

            decimal actualPricePerNight = booking.GetPricePerNight();
            decimal actualTotalPrice = booking.GetTotalPrice();
            decimal actualGST = booking.GetGST();
            decimal actualFinalPrice = booking.GetFinalBilledPrice();

            Console.WriteLine("TC-113: All Booking Data Verification");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Hotel Name: " + actualHotelName);
            Console.WriteLine("Location: " + actualLocation);
            Console.WriteLine("Room Type: " + actualRoomType);
            Console.WriteLine("Room Count: " + actualRoomCount);
            Console.WriteLine("Total Days: " + actualTotalDays);
            Console.WriteLine("Price Per Night: AUD " + actualPricePerNight);
            Console.WriteLine("Total Price: AUD " + actualTotalPrice);
            Console.WriteLine("GST: AUD " + actualGST);
            Console.WriteLine("Final Billed Price: AUD " + actualFinalPrice);

            Assert.Multiple(() =>
            {
                Assert.That(actualHotelName, Is.EqualTo("Hotel Creek"),
                    "TC-113: Hotel Name mismatch.");

                Assert.That(actualLocation, Is.EqualTo("Sydney"),
                    "TC-113: Location mismatch.");

                Assert.That(actualRoomType, Is.EqualTo("Standard"),
                    "TC-113: Room Type mismatch.");

                Assert.That(actualRoomCount, Is.EqualTo("2 Room(s)"),
                    "TC-113: Room Count mismatch.");

                Assert.That(actualTotalDays, Is.EqualTo("1 Day(s)"),
                    "TC-113: Total Days mismatch.");

                Assert.That(actualPricePerNight, Is.EqualTo(125m),
                    "TC-113: Price Per Night mismatch.");

                Assert.That(actualGST, Is.EqualTo(actualTotalPrice * 0.10m),
                    "TC-113: GST calculation mismatch.");

                Assert.That(actualFinalPrice, Is.EqualTo(actualTotalPrice + actualGST),
                    "TC-113: Final Billed Price mismatch.");
            });

            Console.WriteLine("TC-113: All Booking Data Verified!");
        }

        // TC-114: Verify Order Number Generated
        [Test]
        [AllureStory("Order Number Generation")]
        [AllureDescription("Complete a hotel booking and verify that the booking confirmation page generates a non-empty order number.")]
        public void VerifyOrderNumberGenerated()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney", "Hotel Creek", "Standard",
                "2 - Two", "01/11/2026", "02/11/2026",
                "1 - One", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            BookHotelPage booking = new BookHotelPage();

            booking.FillBookingDetails(
                "Jahangir", "Ahmed", "Karachi Pakistan",
                "4111111111111111", "VISA",
                "December", "2027", "123");

            booking.ClickBookNow();
            booking.WaitForBookingConfirmation();

            BookingConfirmPage confirmation = new BookingConfirmPage();

            string orderNumber = confirmation.GetOrderNumber();

            Console.WriteLine("TC-114: Order Number Verification");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Generated Order Number: " + orderNumber);

            Assert.That(orderNumber, Is.Not.Null.And.Not.Empty,
                "TC-114 Failed: Order Number was not generated.");

            Console.WriteLine("TC-114: Order Number Generated Successfully!");
        }

        // TC-115: Verify Booked Itinerary Details Are Not Editable
        [Test]
        [AllureStory("Itinerary Fields Editability")]
        [AllureDescription("Create a booking, open the booked itinerary, verify the new booking details, and check whether hotel name and location fields are non-editable.")]
        public void VerifyBookedItineraryDetailsAreNotEditable()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            // Step 1: Login
            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            // Step 2: Search Hotel
            SearchHotelPage search = new SearchHotelPage();

            string checkIn = DateTime.Today.ToString("dd/MM/yyyy");
            string checkOut = DateTime.Today.AddDays(1).ToString("dd/MM/yyyy");

            search.SearchHotel(
                "Adelaide", "Hotel Cornice", "Standard",
                "2 - Two", checkIn, checkOut,
                "1 - One", "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            // Step 3: Select Hotel
            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            // Step 4: Fill Booking Details
            BookHotelPage booking = new BookHotelPage();

            booking.FillBookingDetails(
                "Jahangir", "Ahmed", "Karachi Pakistan",
                "4111111111111111", "VISA",
                "December", "2027", "123");

            // Step 5: Create Booking
            booking.ClickBookNow();
            booking.WaitForBookingConfirmation();

            Console.WriteLine("TC-115: Booking Created Successfully!");

            // Step 6: Capture the NEW booking's Order ID
            BookingConfirmPage confirmation = new BookingConfirmPage();

            string orderId = confirmation.GetOrderNumber();

            Console.WriteLine("TC-115 Order ID: " + orderId);

            Assert.That(orderId, Is.Not.Null.And.Not.Empty,
                "TC-115: Order ID was not generated.");

            // Step 7: Open My Itinerary
            confirmation.ClickMyItinerary();

            wait.Until(driver => driver.Url.Contains("BookedItinerary"));

            // Step 8: Verify Itinerary Page
            ItineraryPage itinerary = new ItineraryPage();

            Assert.That(
                itinerary.IsItineraryPageDisplayed(),
                Is.True,
                "TC-115: Booked Itinerary page not displayed.");

            Console.WriteLine("TC-115: Booked Itinerary Page Opened!");

            // Step 9: Print all rows for debugging
            itinerary.PrintBookingRows(orderId);

            // Step 10: Verify ONLY the newly created booking
            Assert.Multiple(() =>
            {
                Assert.That(
                    itinerary.GetHotelName(orderId),
                    Is.EqualTo("Hotel Cornice"),
                    "TC-115: Hotel Name mismatch.");

                Assert.That(
                    itinerary.GetLocation(orderId),
                    Is.EqualTo("Adelaide"),
                    "TC-115: Location mismatch.");

                Assert.That(
                    itinerary.IsHotelNameNotEditable(orderId),
                    Is.True,
                    "TC-115: Hotel Name field is editable.");

                Assert.That(
                    itinerary.IsLocationNotEditable(orderId),
                    Is.True,
                    "TC-115: Location field is editable.");
            });

            Console.WriteLine("TC-115: Booking Details Verified!");
            Console.WriteLine("TC-115: Non-Editable Fields Verified!");
        }

        // Helper Method
        private bool driverUrlContainsLogout()
        {
            return BaseClass.driver.Url.Contains("Logout");
        }
    }
}
