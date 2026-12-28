
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Pages;
using HotelAutomation.Locator;
using System;
using Allure.NUnit;
using Allure.NUnit.Attributes;

namespace HotelAutomation.Tests
{
    [AllureNUnit]
    [AllureFeature("Navigation")]
    public class PageNavigationTest : BaseClass
    {
        [Test]
        [AllureStory("Page Titles and Navigation")]
        [AllureDescription("Verify login page title, Search Hotel page title, Search Hotel navigation, Booked Itinerary navigation, and Booked Itinerary heading and page title.")]
        public void VerifyPageTitlesAndNavigation()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver, TimeSpan.FromSeconds(15));

            // Step 1: Verify Login Page Title
            string loginTitle = BaseClass.driver.Title;

            Console.WriteLine(
                "TC-120: Login Page Title: " + loginTitle);

            Assert.That(
                loginTitle,
                Does.Contain("Adactin"),
                "TC-120: Login page title is incorrect.");

            // Step 2: Login
            LoginPage login = new LoginPage();

            login.Login("jahangir", "CQ90ID");

            wait.Until(driver => driver.Url.Contains("SearchHotel"));

            // Step 3: Verify Search Hotel Page Title
            string searchTitle = BaseClass.driver.Title;

            Console.WriteLine(
                "TC-120: Search Hotel Page Title: " + searchTitle);

            Assert.That(
                searchTitle,
                Does.Contain("Search Hotel"),
                "TC-120: Search Hotel page title is incorrect.");

            // Step 4: Click Search Hotel Navigation
            IWebElement searchHotelLink = wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(
                    By.XPath("//a[contains(@href,'SearchHotel')]"));

                return element.Displayed && element.Enabled
                    ? element : null;
            });

            searchHotelLink.Click();

            wait.Until(driver =>
                driver.Url.Contains("SearchHotel"));

            Assert.That(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.SearchButton).Displayed,
                Is.True,
                "TC-120: Search Hotel form was not displayed.");

            Console.WriteLine(
                "TC-120: Search Hotel Navigation Verified!");

            // Step 5: Click Booked Itinerary Navigation
            IWebElement itineraryLink = wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(
                    By.XPath("//a[contains(@href,'BookedItinerary')]"));

                return element.Displayed && element.Enabled
                    ? element : null;
            });

            itineraryLink.Click();

            wait.Until(driver =>
                driver.Url.Contains("BookedItinerary"));

            // Step 6: Diagnostic Information
            Console.WriteLine("--------------------------------");
            Console.WriteLine("TC-120: Booked Itinerary Diagnostics");

            Console.WriteLine(
                "Current URL: " + BaseClass.driver.Url);

            string itineraryTitle = BaseClass.driver.Title;

            Console.WriteLine(
                "Current Page Title: " + itineraryTitle);

            // Step 7: Verify Booked Itinerary Heading
            IWebElement heading = wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(
                    ItineraryLocator.PageHeading);

                return element.Displayed ? element : null;
            });

            Console.WriteLine(
                "Booked Itinerary Heading Displayed: "
                + heading.Displayed);

            Assert.That(
                heading.Displayed,
                Is.True,
                "TC-120: Booked Itinerary heading was not displayed.");

            // Step 8: Verify Page Title
            Assert.That(
                itineraryTitle,
                Does.Contain("Booked Itinerary"),
                "TC-120: Booked Itinerary page title is incorrect.");

            Console.WriteLine(
                "TC-120: Booked Itinerary Navigation Verified!");

            Console.WriteLine(
                "TC-120: All Page Titles and Navigation Verified!");
        }
    }
}
