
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
    [AllureFeature("Select Hotel")]
    public class SelectHotelTest : BaseClass
    {
        [Test]
        [AllureStory("Hotel Details and Price Verification")]
        [AllureDescription("Verify selected hotel details including location, check-in and check-out dates, room count, room type, and total price excluding GST. Then verify navigation to the booking page.")]
        public void VerifySelectHotel()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            // Step 1: Login
            LoginPage login = new LoginPage();

            login.Login("jahangir", "CQ90ID");

            wait.Until(driver =>
                driver.Url.Contains("SearchHotel")
            );

            Console.WriteLine("Login Successful!");

            // Step 2: Search Hotel
            SearchHotelPage search = new SearchHotelPage();

            search.SelectLocation("Sydney");

            string searchLocation =
                search.GetSelectedLocation();

            search.SelectHotel("Hotel Creek");
            search.SelectRoomType("Standard");
            search.SelectNumberOfRooms("1 - One");

            string expectedCheckInDate = "01/11/2026";
            string expectedCheckOutDate = "03/11/2026";

            search.EnterCheckInDate(expectedCheckInDate);
            search.EnterCheckOutDate(expectedCheckOutDate);

            search.SelectAdults("2 - Two");
            search.SelectChildren("0 - None");

            search.ClickSearchButton();

            wait.Until(driver =>
                driver.Url.Contains("SelectHotel")
            );

            Console.WriteLine("Hotel Search Successful!");

            // Step 3: TC-104 - Verify Location
            SelectHotelPage select = new SelectHotelPage();

            string selectHotelLocation =
                select.GetLocation();

            Assert.That(
                selectHotelLocation,
                Is.EqualTo(searchLocation),
                "TC-104 Failed: Location does not match!"
            );

            Console.WriteLine(
                "TC-104 Passed: Location Matched Successfully!"
            );

            // Step 4: TC-105 - Verify Check-in Date
            string actualCheckInDate =
                select.GetCheckInDate();

            Assert.That(
                actualCheckInDate,
                Is.EqualTo(expectedCheckInDate),
                "TC-105 Failed: Check-in Date does not match!"
            );

            Console.WriteLine(
                "TC-105 Passed: Check-in Date Matched!"
            );

            // Step 5: TC-105 - Verify Check-out Date
            string actualCheckOutDate =
                select.GetCheckOutDate();

            Assert.That(
                actualCheckOutDate,
                Is.EqualTo(expectedCheckOutDate),
                "TC-105 Failed: Check-out Date does not match!"
            );

            Console.WriteLine(
                "TC-105 Passed: Check-out Date Matched!"
            );

            // Step 6: TC-106 - Verify Room Count
            string actualRoomCount =
                select.GetRoomCount();

            string expectedRoomCount = "1 Rooms";

            Assert.That(
                actualRoomCount,
                Is.EqualTo(expectedRoomCount),
                "TC-106 Failed: Room count does not match!"
            );

            Console.WriteLine(
                "TC-106 Passed: Room Count Matched Successfully!"
            );

            // Step 7: TC-107 - Verify Room Type
            string actualRoomType =
                select.GetRoomType();

            string expectedRoomType = "Standard";

            Assert.That(
                actualRoomType,
                Is.EqualTo(expectedRoomType),
                "TC-107 Failed: Room Type does not match!"
            );

            Console.WriteLine(
                "TC-107 Passed: Room Type Matched Successfully!"
            );

            // Step 8: TC-108 - Verify Total Price Excluding GST

            decimal pricePerNight =
                select.GetPricePerNight();

            decimal actualTotalPrice =
                select.GetTotalPrice();

            int roomCount = 1;

            DateTime checkIn = DateTime.ParseExact(
                expectedCheckInDate,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture
            );

            DateTime checkOut = DateTime.ParseExact(
                expectedCheckOutDate,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture
            );

            int numberOfNights =
                (checkOut - checkIn).Days;

            decimal expectedTotalPrice =
                pricePerNight * roomCount * numberOfNights;

            TestContext.WriteLine(
                "========== TC-108 PRICE DETAILS =========="
            );

            TestContext.WriteLine(
                "Price Per Night: " + pricePerNight
            );

            TestContext.WriteLine(
                "Room Count: " + roomCount
            );

            TestContext.WriteLine(
                "Number of Nights: " + numberOfNights
            );

            TestContext.WriteLine(
                "Expected Total Price: " + expectedTotalPrice
            );

            TestContext.WriteLine(
                "Actual Website Total Price: " + actualTotalPrice
            );

            Assert.That(
                actualTotalPrice,
                Is.EqualTo(expectedTotalPrice),
                "TC-108 Failed: Total Price excluding GST is incorrect!"
            );

            TestContext.WriteLine(
                "TC-108 Passed: Total Price excluding GST Matched!"
            );

            // Step 9: Select Hotel
            select.SelectHotelAndContinue();

            // Step 10: Verify Booking Page Navigation
            wait.Until(driver =>
                driver.Url.Contains("BookHotel")
            );

            Assert.That(
                BaseClass.driver.Url,
                Does.Contain("BookHotel"),
                "Hotel Selection Failed!"
            );

            Console.WriteLine(
                "Hotel Selected Successfully!"
            );
        }
    }
}
