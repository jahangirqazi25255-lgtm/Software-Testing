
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
    [AllureFeature("Search Hotel")]
    public class SearchHotelTest : BaseClass
    {
        // TC-101: Verify Normal Hotel Search
        [Test]
        [AllureStory("Valid Hotel Search")]
        [AllureDescription("Verify that a user can successfully search for a hotel using valid search details.")]
        public void VerifySearchHotel()
        {
            LoginPage login = new LoginPage();

            login.Login("jahangir", "CQ90ID");

            Console.WriteLine("Login Completed!");

            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            wait.Until(driver =>
                driver.Url.Contains("SearchHotel")
            );

            Console.WriteLine("Search Hotel Page Opened!");

            SearchHotelPage search = new SearchHotelPage();

            search.SearchHotel(
                "Sydney",
                "Hotel Creek",
                "Standard",
                "1 - One",
                "01/11/2026",
                "03/11/2026",
                "2 - Two",
                "0 - None"
            );

            Console.WriteLine("Hotel Search Completed!");

            wait.Until(driver =>
                driver.Url.Contains("SelectHotel")
            );

            Assert.That(
                BaseClass.driver.Url,
                Does.Contain("SelectHotel"),
                "Hotel Search Failed!"
            );

            Console.WriteLine("Hotel Search Test Passed!");
        }


        // TC-102: Verify Check-in Date Later Than Check-out Date
        [Test]
        [AllureStory("Invalid Date Sequence")]
        [AllureDescription("Verify that the application displays validation messages when the check-in date is later than the check-out date.")]
        public void VerifyCheckInDateLaterThanCheckOutDate()
        {
            LoginPage login = new LoginPage();

            login.Login("jahangir", "CQ90ID");

            Console.WriteLine("TC-102: Login Completed!");

            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            wait.Until(driver =>
                driver.Url.Contains("SearchHotel")
            );

            Console.WriteLine("TC-102: Search Hotel Page Opened!");

            SearchHotelPage search = new SearchHotelPage();

            string checkInDate = DateTime.Today
                .AddDays(7)
                .ToString("dd/MM/yyyy");

            string checkOutDate = DateTime.Today
                .AddDays(5)
                .ToString("dd/MM/yyyy");

            Console.WriteLine("TC-102 Check-in: " + checkInDate);
            Console.WriteLine("TC-102 Check-out: " + checkOutDate);

            search.SearchHotel(
                "Sydney",
                "Hotel Creek",
                "Standard",
                "1 - One",
                checkInDate,
                checkOutDate,
                "2 - Two",
                "0 - None"
            );

            Console.WriteLine("TC-102: Search Button Clicked!");

            string pageText = BaseClass.driver
                .FindElement(By.TagName("body"))
                .Text;

            Console.WriteLine("TC-102 Page Response:");
            Console.WriteLine(pageText);

            Assert.That(
                pageText.ToLower(),
                Does.Contain(
                    "check-in date shall be before than check-out date"
                ),
                "TC-102 Failed: Check-in date validation message was not displayed."
            );

            Assert.That(
                pageText.ToLower(),
                Does.Contain(
                    "check-out date shall be after than check-in date"
                ),
                "TC-102 Failed: Check-out date validation message was not displayed."
            );

            Console.WriteLine(
                "TC-102 Passed: Both Date Validation Messages Displayed!"
            );
        }


        // TC-103: Verify Past Date Validation
        [Test]
        [AllureStory("Past Date Validation")]
        [AllureDescription("Check whether the application prevents users from searching with past check-in and check-out dates. Actual application behavior is recorded by the test.")]
        public void VerifyPastDateValidation()
        {
            LoginPage login = new LoginPage();

            login.Login("jahangir", "CQ90ID");

            Console.WriteLine("TC-103: Login Completed!");

            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            wait.Until(driver =>
                driver.Url.Contains("SearchHotel")
            );

            Console.WriteLine("TC-103: Search Hotel Page Opened!");

            SearchHotelPage search = new SearchHotelPage();

            // Check-in: Today - 5 days
            // Check-out: Today - 3 days
            string checkInDate = DateTime.Today
                .AddDays(-5)
                .ToString("dd/MM/yyyy");

            string checkOutDate = DateTime.Today
                .AddDays(-3)
                .ToString("dd/MM/yyyy");

            Console.WriteLine("TC-103 Check-in: " + checkInDate);
            Console.WriteLine("TC-103 Check-out: " + checkOutDate);

            search.SearchHotel(
                "Sydney",
                "Hotel Creek",
                "Standard",
                "1 - One",
                checkInDate,
                checkOutDate,
                "2 - Two",
                "0 - None"
            );

            Console.WriteLine("TC-103: Search Button Clicked!");

            string pageText = BaseClass.driver
                .FindElement(By.TagName("body"))
                .Text;

            Console.WriteLine("TC-103 Page Response:");
            Console.WriteLine(pageText);

            // Diagnostic check only.
            // Actual validation message will be confirmed after inspecting the result.
            Assert.That(
                BaseClass.driver.Url,
                Does.Contain("SearchHotel"),
                "TC-103: Application navigated away from Search Hotel page."
            );

            Console.WriteLine(
                "TC-103: Diagnostic Run Completed. Inspect Validation Response."
            );
        }
    }
}
