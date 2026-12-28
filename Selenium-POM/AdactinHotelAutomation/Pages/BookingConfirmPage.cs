using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Locator;
using System;

namespace HotelAutomation.Pages
{
    public class BookingConfirmPage
    {
        private IWebDriver Driver => BaseClass.driver;

        private IWebElement WaitForElement(By locator)
        {
            WebDriverWait wait = new WebDriverWait(
                Driver, TimeSpan.FromSeconds(10));

            return wait.Until(d => d.FindElement(locator));
        }

        // TC-114: Get Generated Order Number
        public string GetOrderNumber()
        {
            return WaitForElement(
                BookingConfirmLocator.OrderNumber
            ).GetAttribute("value");
        }

        // TC-114: Verify Order Number Exists
        public bool IsOrderNumberGenerated()
        {
            string orderNumber = GetOrderNumber();

            return !string.IsNullOrWhiteSpace(orderNumber);
        }

        // TC-115: Navigate to My Itinerary
        public void ClickMyItinerary()
        {
            WaitForElement(
                BookingConfirmLocator.MyItineraryButton
            ).Click();

            Console.WriteLine("My Itinerary Button Clicked!");
        }

        public void ClickLogout()
        {
            WaitForElement(
                BookingConfirmLocator.LogoutButton
            ).Click();
        }

        public bool IsLogoutButtonDisplayed()
        {
            return Driver.FindElement(
                BookingConfirmLocator.LogoutButton).Displayed;
        }

        public bool IsLoggedOut()
        {
            return Driver.Url.Contains("Logout");
        }
    }
}