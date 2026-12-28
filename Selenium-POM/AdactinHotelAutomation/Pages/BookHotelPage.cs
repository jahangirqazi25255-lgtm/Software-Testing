
using System;
using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Locator;

namespace HotelAutomation.Pages
{
    public class BookHotelPage
    {
        private IWebDriver Driver => BaseClass.driver;

        private IWebElement WaitForElement(By locator)
        {
            WebDriverWait wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(15)
            );

            wait.Until(d => d.FindElement(locator).Displayed);

            return Driver.FindElement(locator);
        }

        // Booking Form Methods

        public void EnterFirstName(string firstName)
        {
            WaitForElement(BookHotelLocator.FirstName).SendKeys(firstName);
        }

        public void EnterLastName(string lastName)
        {
            WaitForElement(BookHotelLocator.LastName).SendKeys(lastName);
        }

        public void EnterAddress(string address)
        {
            WaitForElement(BookHotelLocator.BillingAddress).SendKeys(address);
        }

        public void EnterCreditCard(string cardNumber)
        {
            WaitForElement(BookHotelLocator.CreditCardNumber).SendKeys(cardNumber);
        }

        public void SelectCardType(string cardType)
        {
            SelectElement select = new SelectElement(
                WaitForElement(BookHotelLocator.CreditCardType)
            );

            select.SelectByText(cardType);
        }

        public void SelectExpiryMonth(string month)
        {
            SelectElement select = new SelectElement(
                WaitForElement(BookHotelLocator.ExpiryMonth)
            );

            select.SelectByText(month);
        }

        public void SelectExpiryYear(string year)
        {
            SelectElement select = new SelectElement(
                WaitForElement(BookHotelLocator.ExpiryYear)
            );

            select.SelectByText(year);
        }

        public void EnterCVV(string cvv)
        {
            WaitForElement(BookHotelLocator.CVV).SendKeys(cvv);
        }

        public void FillBookingDetails(
            string firstName,
            string lastName,
            string address,
            string cardNumber,
            string cardType,
            string month,
            string year,
            string cvv)
        {
            EnterFirstName(firstName);
            EnterLastName(lastName);
            EnterAddress(address);
            EnterCreditCard(cardNumber);
            SelectCardType(cardType);
            SelectExpiryMonth(month);
            SelectExpiryYear(year);
            EnterCVV(cvv);

            Console.WriteLine("Booking form fields filled.");
        }

        // Get Booking Form Values

        public string GetFirstName()
        {
            return WaitForElement(BookHotelLocator.FirstName)
                .GetAttribute("value") ?? "";
        }

        public string GetLastName()
        {
            return WaitForElement(BookHotelLocator.LastName)
                .GetAttribute("value") ?? "";
        }

        public string GetAddress()
        {
            return WaitForElement(BookHotelLocator.BillingAddress)
                .GetAttribute("value") ?? "";
        }

        public string GetCardType()
        {
            return new SelectElement(
                WaitForElement(BookHotelLocator.CreditCardType)
            ).SelectedOption.Text;
        }

        public string GetExpiryMonth()
        {
            return new SelectElement(
                WaitForElement(BookHotelLocator.ExpiryMonth)
            ).SelectedOption.Text;
        }

        public string GetExpiryYear()
        {
            return new SelectElement(
                WaitForElement(BookHotelLocator.ExpiryYear)
            ).SelectedOption.Text;
        }

        public string GetCreditCardNumber()
        {
            return WaitForElement(BookHotelLocator.CreditCardNumber)
                .GetAttribute("value") ?? "";
        }

        public string GetCVV()
        {
            return WaitForElement(BookHotelLocator.CVV)
                .GetAttribute("value") ?? "";
        }

        // TC-110: Price Reading Method

        private decimal ReadPrice(By locator)
        {
            string value = WaitForElement(locator)
                .GetAttribute("value") ?? "";

            string numericValue = value
                .Replace("AUD $", "")
                .Trim();

            return decimal.Parse(
                numericValue,
                CultureInfo.InvariantCulture
            );
        }

        // TC-110: Price Getters

        public decimal GetTotalPrice()
        {
            return ReadPrice(BookHotelLocator.TotalPrice);
        }

        public decimal GetGST()
        {
            return ReadPrice(BookHotelLocator.GST);
        }

        public decimal GetFinalBilledPrice()
        {
            return ReadPrice(BookHotelLocator.FinalBilledPrice);
        }

        // TC-110: Additional Booking Details

        public string GetRoomCount()
        {
            return WaitForElement(BookHotelLocator.RoomCount)
                .GetAttribute("value") ?? "";
        }

        public decimal GetPricePerNight()
        {
            return ReadPrice(BookHotelLocator.PricePerNight);
        }

        public string GetTotalDays()
        {
            return WaitForElement(BookHotelLocator.TotalDays)
                .GetAttribute("value") ?? "";
        }

        // TC-111: Hotel Details Getters

        public string GetHotelName()
        {
            return WaitForElement(BookHotelLocator.HotelName)
                .GetAttribute("value") ?? "";
        }

        public string GetLocation()
        {
            return WaitForElement(BookHotelLocator.Location)
                .GetAttribute("value") ?? "";
        }

        public string GetRoomType()
        {
            return WaitForElement(BookHotelLocator.RoomType)
                .GetAttribute("value") ?? "";
        }

        // Booking Actions

        public void ClickBookNow()
        {
            WaitForElement(BookHotelLocator.BookNowButton).Click();

            Console.WriteLine("Book Now button clicked.");
        }

        public void WaitForBookingConfirmation()
        {
            WebDriverWait wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(20)
            );

            wait.Until(d =>
                d.Url.Contains(
                    "BookingConfirm",
                    StringComparison.OrdinalIgnoreCase
                )
            );

            Console.WriteLine("Booking confirmation page opened.");
        }
    }
}
