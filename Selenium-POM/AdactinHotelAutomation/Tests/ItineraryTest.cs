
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
    [AllureFeature("Booked Itinerary")]
    public class ItineraryTest : BaseClass
    {
        // TC-116: Verify Booked Itinerary Matches Booking
        [Test]
        [AllureStory("Itinerary and Booking Details Comparison")]
        [AllureDescription("Create a hotel booking and verify that the booked itinerary matches the original booking details, including hotel, location, room type, room count, and check-in and check-out dates.")]
        public void VerifyBookedItineraryMatchesBooking()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            // Step 1: Login
            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            // Step 2: Prepare Test Data
            string checkIn = DateTime.Today.ToString("dd/MM/yyyy");
            string checkOut = DateTime.Today.AddDays(1)
                .ToString("dd/MM/yyyy");

            // Step 3: Search Hotel
            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney",
                "Hotel Creek",
                "Standard",
                "2 - Two",
                checkIn,
                checkOut,
                "1 - One",
                "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            // Step 4: Select Hotel
            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            // Step 5: Fill Booking Form
            BookHotelPage booking = new BookHotelPage();

            booking.FillBookingDetails(
                "Jahangir",
                "Ahmed",
                "Karachi Pakistan",
                "4111111111111111",
                "VISA",
                "December",
                "2027",
                "123");

            // Step 6: Book Hotel
            booking.ClickBookNow();
            booking.WaitForBookingConfirmation();

            Console.WriteLine("TC-116: Booking Created Successfully!");

            // Step 7: Capture Order ID
            BookingConfirmPage confirmation =
                new BookingConfirmPage();

            string orderId = confirmation.GetOrderNumber();

            Console.WriteLine("TC-116 Order ID: " + orderId);

            Assert.That(
                orderId,
                Is.Not.Null.And.Not.Empty,
                "TC-116: Order ID was not generated.");

            // Step 8: Open My Itinerary
            confirmation.ClickMyItinerary();

            wait.Until(
                driver => driver.Url.Contains("BookedItinerary"));

            // Step 9: Verify Itinerary
            ItineraryPage itinerary = new ItineraryPage();

            Assert.That(
                itinerary.IsItineraryPageDisplayed(),
                Is.True,
                "TC-116: Booked Itinerary page not displayed.");

            // Step 10: Compare Booking Details
            string actualHotel = itinerary.GetHotelName(orderId);
            string actualLocation = itinerary.GetLocation(orderId);
            string actualRoomType = itinerary.GetRoomType(orderId);
            string actualRooms = itinerary.GetRooms(orderId);
            string actualCheckIn = itinerary.GetArrivalDate(orderId);
            string actualCheckOut = itinerary.GetDepartureDate(orderId);

            Console.WriteLine("TC-116: Itinerary Verification");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Order ID: " + orderId);
            Console.WriteLine("Hotel: " + actualHotel);
            Console.WriteLine("Location: " + actualLocation);
            Console.WriteLine("Room Type: " + actualRoomType);
            Console.WriteLine("Rooms: " + actualRooms);
            Console.WriteLine("Check-in: " + actualCheckIn);
            Console.WriteLine("Check-out: " + actualCheckOut);

            Assert.Multiple(() =>
            {
                Assert.That(actualHotel, Is.EqualTo("Hotel Creek"),
                    "TC-116: Hotel Name mismatch.");

                Assert.That(actualLocation, Is.EqualTo("Sydney"),
                    "TC-116: Location mismatch.");

                Assert.That(actualRoomType, Is.EqualTo("Standard"),
                    "TC-116: Room Type mismatch.");

                Assert.That(actualRooms, Is.EqualTo("2 Rooms"),
                    "TC-116: Room Count mismatch.");

                Assert.That(actualCheckIn, Is.EqualTo(checkIn),
                    "TC-116: Check-in Date mismatch.");

                Assert.That(actualCheckOut, Is.EqualTo(checkOut),
                    "TC-116: Check-out Date mismatch.");
            });

            Console.WriteLine(
                "TC-116: Itinerary Details Match Booking!");
        }

        // TC-117: Search Booking Using Order ID
        [Test]
        [AllureStory("Booking Search by Order ID")]
        [AllureDescription("Verify that an existing booking can be found on the Booked Itinerary page by searching with its Order ID.")]
        public void VerifyBookingSearchByOrderId()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            // Step 1: Login
            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            // Step 2: Open Booked Itinerary
            BaseClass.driver.Navigate().GoToUrl(
                "https://adactinhotelapp.com/BookedItinerary.php");

            wait.Until(
                driver => driver.Url.Contains("BookedItinerary"));

            // Step 3: Search Using Existing Order ID
            ItineraryPage itinerary = new ItineraryPage();

            string orderId = "663AU2FSKV";

            itinerary.SearchBookingByOrderId(orderId);

            // Step 4: Verify Booking Is Found
            Assert.That(
                itinerary.IsBookingFound(orderId),
                Is.True,
                "TC-117: Booking was not found using Order ID.");

            Console.WriteLine(
                "TC-117: Booking Found Successfully!");

            Console.WriteLine("Searched Order ID: " + orderId);
        }

        // TC-118: Verify Newly Generated Order Details
        [Test]
        [AllureStory("New Order Details Verification")]
        [AllureDescription("Create a new booking, search for its generated Order ID in Booked Itinerary, and verify all saved booking details.")]
        public void VerifyNewOrderDetailsInBookedItinerary()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            // Step 1: Login
            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            // Step 2: Prepare Booking Data
            string checkIn = DateTime.Today.ToString("dd/MM/yyyy");
            string checkOut = DateTime.Today.AddDays(1)
                .ToString("dd/MM/yyyy");

            // Step 3: Search Hotel
            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney",
                "Hotel Creek",
                "Standard",
                "2 - Two",
                checkIn,
                checkOut,
                "1 - One",
                "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            // Step 4: Select Hotel
            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            // Step 5: Fill Booking Details
            BookHotelPage booking = new BookHotelPage();

            booking.FillBookingDetails(
                "Jahangir",
                "Ahmed",
                "Karachi Pakistan",
                "4111111111111111",
                "VISA",
                "December",
                "2027",
                "123");

            // Step 6: Confirm Booking
            booking.ClickBookNow();
            booking.WaitForBookingConfirmation();

            Console.WriteLine("TC-118: Booking Created Successfully!");

            // Step 7: Capture Newly Generated Order ID
            BookingConfirmPage confirmation =
                new BookingConfirmPage();

            string orderId = confirmation.GetOrderNumber();

            Console.WriteLine("TC-118 Order ID: " + orderId);

            Assert.That(
                orderId,
                Is.Not.Null.And.Not.Empty,
                "TC-118: Order ID was not generated.");

            // Step 8: Open Booked Itinerary
            confirmation.ClickMyItinerary();

            wait.Until(
                driver => driver.Url.Contains("BookedItinerary"));

            // Step 9: Search Newly Generated Order ID
            ItineraryPage itinerary = new ItineraryPage();

            itinerary.SearchBookingByOrderId(orderId);

            Assert.That(
                itinerary.IsBookingFound(orderId),
                Is.True,
                "TC-118: Newly generated booking was not found.");

            // Step 10: Read Booking Details
            string actualHotel = itinerary.GetHotelName(orderId);
            string actualLocation = itinerary.GetLocation(orderId);
            string actualRoomType = itinerary.GetRoomType(orderId);
            string actualRooms = itinerary.GetRooms(orderId);
            string actualCheckIn = itinerary.GetArrivalDate(orderId);
            string actualCheckOut = itinerary.GetDepartureDate(orderId);

            Console.WriteLine("TC-118: Searched Booking Details");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Order ID: " + orderId);
            Console.WriteLine("Hotel: " + actualHotel);
            Console.WriteLine("Location: " + actualLocation);
            Console.WriteLine("Room Type: " + actualRoomType);
            Console.WriteLine("Rooms: " + actualRooms);
            Console.WriteLine("Check-in: " + actualCheckIn);
            Console.WriteLine("Check-out: " + actualCheckOut);

            // Step 11: Verify All Details
            Assert.Multiple(() =>
            {
                Assert.That(actualHotel, Is.EqualTo("Hotel Creek"),
                    "TC-118: Hotel Name mismatch.");

                Assert.That(actualLocation, Is.EqualTo("Sydney"),
                    "TC-118: Location mismatch.");

                Assert.That(actualRoomType, Is.EqualTo("Standard"),
                    "TC-118: Room Type mismatch.");

                Assert.That(actualRooms, Is.EqualTo("2 Rooms"),
                    "TC-118: Room Count mismatch.");

                Assert.That(actualCheckIn, Is.EqualTo(checkIn),
                    "TC-118: Check-in Date mismatch.");

                Assert.That(actualCheckOut, Is.EqualTo(checkOut),
                    "TC-118: Check-out Date mismatch.");
            });

            Console.WriteLine(
                "TC-118: All Searched Booking Details Match!");
        }

        // TC-119: Cancel Order and Verify It Is Removed
        [Test]
        [AllureStory("Order Cancellation")]
        [AllureDescription("Create a booking, find it in Booked Itinerary, cancel the booking, and verify that it is marked as cancelled.")]
        public void VerifyOrderCancellation()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            // Step 1: Login
            LoginPage login = new LoginPage();
            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            // Step 2: Prepare Booking Data
            string checkIn = DateTime.Today.ToString("dd/MM/yyyy");
            string checkOut = DateTime.Today.AddDays(1)
                .ToString("dd/MM/yyyy");

            // Step 3: Search Hotel
            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney",
                "Hotel Creek",
                "Standard",
                "2 - Two",
                checkIn,
                checkOut,
                "1 - One",
                "0 - None");

            wait.Until(driver => driver.Url.Contains("SelectHotel"));

            // Step 4: Select Hotel
            SelectHotelPage select = new SelectHotelPage();
            select.SelectHotelAndContinue();

            wait.Until(driver => driver.Url.Contains("BookHotel"));

            // Step 5: Fill Booking Details
            BookHotelPage booking = new BookHotelPage();

            booking.FillBookingDetails(
                "Jahangir",
                "Ahmed",
                "Karachi Pakistan",
                "4111111111111111",
                "VISA",
                "December",
                "2027",
                "123");

            // Step 6: Create Booking
            booking.ClickBookNow();
            booking.WaitForBookingConfirmation();

            Console.WriteLine("TC-119: Booking Created Successfully!");

            // Step 7: Capture Order ID
            BookingConfirmPage confirmation =
                new BookingConfirmPage();

            string orderId = confirmation.GetOrderNumber();

            Console.WriteLine("TC-119 Order ID: " + orderId);

            Assert.That(
                orderId,
                Is.Not.Null.And.Not.Empty,
                "TC-119: Order ID was not generated.");

            // Step 8: Open Booked Itinerary
            confirmation.ClickMyItinerary();

            wait.Until(
                driver => driver.Url.Contains("BookedItinerary"));

            // Step 9: Search Booking
            ItineraryPage itinerary = new ItineraryPage();

            itinerary.SearchBookingByOrderId(orderId);

            Assert.That(
                itinerary.IsBookingFound(orderId),
                Is.True,
                "TC-119: Booking was not found before cancellation.");

            Console.WriteLine(
                "TC-119: Booking Found Before Cancellation!");

            // Step 10: Cancel Booking
            itinerary.CancelBookingByOrderId(orderId);

            // Step 11: Verify Booking Is Cancelled
            Assert.That(
                itinerary.IsBookingCancelled(orderId),
                Is.True,
                "TC-119: Booking still exists after cancellation.");

            Console.WriteLine(
                "TC-119: Booking Cancelled Successfully!");

            Console.WriteLine(
                "TC-119: Order No Longer Exists In Itinerary!");
        }
    }
}
