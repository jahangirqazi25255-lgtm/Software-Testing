
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Locator;
using System;
using System.Collections.ObjectModel;

namespace HotelAutomation.Pages
{
    public class ItineraryPage
    {
        private IWebDriver Driver => BaseClass.driver;

        private IWebElement WaitForElement(By locator)
        {
            WebDriverWait wait = new WebDriverWait(
                Driver, TimeSpan.FromSeconds(10));

            return wait.Until(d => d.FindElement(locator));
        }

        // TC-115: Verify Itinerary Page
        public bool IsItineraryPageDisplayed()
        {
            return WaitForElement(
                ItineraryLocator.PageHeading).Displayed;
        }

        // Find all Order ID fields
        private ReadOnlyCollection<IWebElement> GetAllOrderFields()
        {
            return Driver.FindElements(
                By.XPath(
                    "//input[starts-with(@id,'order_id_')]"));
        }

        // Find the exact booking row using actual Order ID
        private IWebElement GetBookingRow(string orderId)
        {
            WebDriverWait wait = new WebDriverWait(
                Driver, TimeSpan.FromSeconds(10));

            return wait.Until<IWebElement>(driver =>
            {
                var orderFields = GetAllOrderFields();

                foreach (var orderField in orderFields)
                {
                    string actualOrderId =
                        orderField.GetAttribute("value") ?? "";

                    if (actualOrderId == orderId)
                    {
                        return orderField.FindElement(
                            By.XPath("./ancestor::tr[1]"));
                    }
                }

                return null;
            });
        }

        // Find a field inside the exact booking row
        private IWebElement GetBookingField(
            string orderId, string fieldPrefix)
        {
            IWebElement row = GetBookingRow(orderId);

            return row.FindElement(
                By.XPath(
                    ".//input[starts-with(@id,'" +
                    fieldPrefix + "_')]"));
        }

        // Get field value
        private string GetFieldValue(
            string orderId, string fieldPrefix)
        {
            return GetBookingField(
                orderId, fieldPrefix).GetAttribute("value") ?? "";
        }

        // TC-115 / TC-116: Get Booking Details
        public string GetHotelName(string orderId)
        {
            return GetFieldValue(orderId, "hotel_name");
        }

        public string GetLocation(string orderId)
        {
            return GetFieldValue(orderId, "location");
        }

        public string GetRooms(string orderId)
        {
            return GetFieldValue(orderId, "rooms");
        }

        public string GetFirstName(string orderId)
        {
            return GetFieldValue(orderId, "first_name");
        }

        public string GetLastName(string orderId)
        {
            return GetFieldValue(orderId, "last_name");
        }

        public string GetArrivalDate(string orderId)
        {
            return GetFieldValue(orderId, "arr_date");
        }

        public string GetDepartureDate(string orderId)
        {
            return GetFieldValue(orderId, "dep_date");
        }

        public string GetRoomType(string orderId)
        {
            return GetFieldValue(orderId, "room_type");
        }

        // TC-115: Debug all itinerary Order ID fields
        public void PrintBookingRows(string expectedOrderId)
        {
            var orderFields = GetAllOrderFields();

            Console.WriteLine(
                "Expected Order ID: " + expectedOrderId);

            Console.WriteLine(
                "Total Order ID Fields Found: " +
                orderFields.Count);

            foreach (var orderField in orderFields)
            {
                string orderId =
                    orderField.GetAttribute("value") ?? "";

                string fieldId =
                    orderField.GetAttribute("id") ?? "";

                Console.WriteLine("--------------------------------");
                Console.WriteLine("Order Field ID: " + fieldId);
                Console.WriteLine("Order ID Value: " + orderId);

                try
                {
                    IWebElement row = orderField.FindElement(
                        By.XPath("./ancestor::tr[1]"));

                    Console.WriteLine("Row HTML:");
                    Console.WriteLine(
                        row.GetAttribute("outerHTML"));

                    var hotelFields = row.FindElements(
                        By.XPath(
                            ".//input[starts-with(@id,'hotel_name_')]"));

                    var locationFields = row.FindElements(
                        By.XPath(
                            ".//input[starts-with(@id,'location_')]"));

                    string hotel = hotelFields.Count > 0
                        ? hotelFields[0].GetAttribute("value") ?? ""
                        : "NOT FOUND";

                    string location = locationFields.Count > 0
                        ? locationFields[0].GetAttribute("value") ?? ""
                        : "NOT FOUND";

                    Console.WriteLine("Hotel: " + hotel);
                    Console.WriteLine("Location: " + location);
                }
                catch (NoSuchElementException ex)
                {
                    Console.WriteLine(
                        "Row Error: " + ex.Message);
                }
            }
        }

        // TC-115: Verify field is not editable
        private bool IsFieldNotEditable(
            string orderId, string fieldPrefix)
        {
            IWebElement field = GetBookingField(
                orderId, fieldPrefix);

            string originalValue =
                field.GetAttribute("value") ?? "";

            bool isReadOnly =
                field.GetAttribute("readonly") != null;

            bool isDisabled = !field.Enabled;

            if (isReadOnly || isDisabled)
                return true;

            try
            {
                field.Click();
                field.SendKeys(Keys.Control + "a");
                field.SendKeys("TestChange");

                string changedValue =
                    field.GetAttribute("value") ?? "";

                bool wasChanged =
                    changedValue != originalValue;

                // Restore original value
                if (wasChanged)
                {
                    field.Click();
                    field.SendKeys(Keys.Control + "a");
                    field.SendKeys(originalValue);
                }

                return !wasChanged;
            }
            catch (InvalidElementStateException)
            {
                return true;
            }
        }

        public bool IsHotelNameNotEditable(string orderId)
        {
            return IsFieldNotEditable(
                orderId, "hotel_name");
        }

        public bool IsLocationNotEditable(string orderId)
        {
            return IsFieldNotEditable(
                orderId, "location");
        }

        // TC-117: Search Booking Using Order ID
        public void SearchBookingByOrderId(string orderId)
        {
            IWebElement searchBox =
                WaitForElement(
                    ItineraryLocator.SearchOrderIdInput);

            searchBox.Clear();
            searchBox.SendKeys(orderId);

            WaitForElement(
                ItineraryLocator.SearchOrderIdButton).Click();

            Console.WriteLine(
                "Order ID Search Submitted!");
        }

        // TC-117: Verify searched booking exists
        public bool IsBookingFound(string orderId)
        {
            try
            {
                return GetBookingRow(orderId).Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // TC-119: Cancel booking using Order ID
        public void CancelBookingByOrderId(string orderId)
        {
            IWebElement bookingRow = GetBookingRow(orderId);

            IWebElement cancelButton = bookingRow.FindElement(
                By.XPath(
                    ".//input[starts-with(@id,'btn_id_')]"));

            cancelButton.Click();

            Console.WriteLine(
                "TC-119: Cancel Button Clicked!");

            // Wait for JavaScript confirmation popup
            WebDriverWait wait = new WebDriverWait(
                Driver, TimeSpan.FromSeconds(10));

            IAlert alert = wait.Until<IAlert>(driver =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            Console.WriteLine(
                "TC-119: Confirmation Popup Displayed!");

            // Click Yes on confirmation popup
            alert.Accept();

            Console.WriteLine(
                "TC-119: Cancellation Confirmed!");
        }

        // TC-119: Verify booking no longer exists
        public bool IsBookingCancelled(string orderId)
        {
            WebDriverWait wait = new WebDriverWait(
                Driver, TimeSpan.FromSeconds(15));

            return wait.Until(driver =>
            {
                var orderFields = GetAllOrderFields();

                foreach (var orderField in orderFields)
                {
                    string actualOrderId =
                        orderField.GetAttribute("value") ?? "";

                    if (actualOrderId == orderId)
                    {
                        return false;
                    }
                }

                return true;
            });
        }
    }
}
