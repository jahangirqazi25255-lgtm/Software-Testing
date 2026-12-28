
using System;
using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Locator;

namespace HotelAutomation.Pages
{
    public class SelectHotelPage
    {
        // Get Location Displayed on Select Hotel Page
        public string GetLocation()
        {
            Console.WriteLine(
                "Reading Location from Select Hotel Page..."
            );

            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement location = wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(
                    SelectHotelLocator.Location
                );

                if (element.Displayed && element.Enabled)
                    return element;

                return null;
            });

            string selectedLocation =
                location.GetAttribute("value") ?? "";

            if (string.IsNullOrWhiteSpace(selectedLocation))
            {
                throw new Exception(
                    "Location value is empty on Select Hotel Page!"
                );
            }

            Console.WriteLine(
                "Location on Select Hotel Page: " + selectedLocation
            );

            return selectedLocation;
        }

        // Get Check-in Date from Select Hotel Page
        public string GetCheckInDate()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement element = wait.Until(driver =>
                driver.FindElement(SelectHotelLocator.CheckInDate)
            );

            string date = element.GetAttribute("value") ?? "";

            Console.WriteLine(
                "Check-in Date on Select Hotel Page: " + date
            );

            return date;
        }

        // Get Check-out Date from Select Hotel Page
        public string GetCheckOutDate()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement element = wait.Until(driver =>
                driver.FindElement(SelectHotelLocator.CheckOutDate)
            );

            string date = element.GetAttribute("value") ?? "";

            Console.WriteLine(
                "Check-out Date on Select Hotel Page: " + date
            );

            return date;
        }

        // Get Room Count from Select Hotel Page
        public string GetRoomCount()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement element = wait.Until(driver =>
                driver.FindElement(SelectHotelLocator.RoomCount)
            );

            string roomCount = element.GetAttribute("value") ?? "";

            Console.WriteLine(
                "Room Count on Select Hotel Page: " + roomCount
            );

            return roomCount;
        }

        // Get Room Type from Select Hotel Page
        public string GetRoomType()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement element = wait.Until(driver =>
                driver.FindElement(SelectHotelLocator.RoomType)
            );

            string roomType = element.GetAttribute("value") ?? "";

            Console.WriteLine(
                "Room Type on Select Hotel Page: " + roomType
            );

            return roomType;
        }

        // TC-108: Get Price Per Night
        public decimal GetPricePerNight()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement element = wait.Until(driver =>
                driver.FindElement(SelectHotelLocator.PricePerNight)
            );

            string priceText =
                element.GetAttribute("value") ?? "";

            string numericPrice = priceText.Replace(
                "AUD $", ""
            ).Trim();

            if (!decimal.TryParse(
                numericPrice,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal price))
            {
                throw new Exception(
                    "Unable to read Price Per Night: " + priceText
                );
            }

            Console.WriteLine(
                "Price Per Night: " + price
            );

            return price;
        }

        // TC-108: Get Total Price
        public decimal GetTotalPrice()
        {
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement element = wait.Until(driver =>
                driver.FindElement(SelectHotelLocator.TotalPrice)
            );

            string totalText =
                element.GetAttribute("value") ?? "";

            string numericTotal = totalText.Replace(
                "AUD $", ""
            ).Trim();

            if (!decimal.TryParse(
                numericTotal,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal total))
            {
                throw new Exception(
                    "Unable to read Total Price: " + totalText
                );
            }

            Console.WriteLine(
                "Total Price on Select Hotel Page: " + total
            );

            return total;
        }

        // Select Hotel
        public void SelectHotel()
        {
            Console.WriteLine("Selecting Hotel...");

            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            IWebElement radioButton = wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(
                    SelectHotelLocator.HotelRadioButton
                );

                if (element.Displayed && element.Enabled)
                    return element;

                throw new NoSuchElementException(
                    "Hotel radio button is not available"
                );
            });

            radioButton.Click();

            Console.WriteLine("Hotel Selected Successfully!");
        }

        // Click Continue Button
        public void ClickContinue()
        {
            Console.WriteLine("Clicking Continue Button...");

            BaseClass.driver.FindElement(
                SelectHotelLocator.ContinueButton
            ).Click();

            Console.WriteLine("Continue Button Clicked!");
        }

        // Complete Selection Process
        public void SelectHotelAndContinue()
        {
            SelectHotel();
            ClickContinue();
        }
    }
}
