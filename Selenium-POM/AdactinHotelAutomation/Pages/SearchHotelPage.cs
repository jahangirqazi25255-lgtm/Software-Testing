
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Locator;

namespace HotelAutomation.Pages
{
    public class SearchHotelPage
    {
        // Select Location
        public void SelectLocation(string location)
        {
            SelectElement select = new SelectElement(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.Location));

            select.SelectByText(location);

            Console.WriteLine("Location Selected: " + location);
        }

        // Get Selected Location
        public string GetSelectedLocation()
        {
            SelectElement select = new SelectElement(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.Location));

            string location = select.SelectedOption.Text;

            Console.WriteLine(
                "Selected Search Location: " + location);

            return location;
        }

        // Select Hotel
        public void SelectHotel(string hotel)
        {
            SelectElement select = new SelectElement(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.Hotels));

            select.SelectByText(hotel);

            Console.WriteLine("Hotel Selected: " + hotel);
        }

        // Select Room Type
        public void SelectRoomType(string roomType)
        {
            SelectElement select = new SelectElement(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.RoomType));

            select.SelectByText(roomType);

            Console.WriteLine("Room Type Selected: " + roomType);
        }

        // Select Number Of Rooms
        public void SelectNumberOfRooms(string rooms)
        {
            SelectElement select = new SelectElement(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.NumberOfRooms));

            select.SelectByText(rooms);

            Console.WriteLine("Rooms Selected: " + rooms);
        }

        // Enter Check In Date
        public void EnterCheckInDate(string date)
        {
            IWebElement checkIn = BaseClass.driver.FindElement(
                SearchHotelLocator.CheckInDate);

            checkIn.Clear();
            checkIn.SendKeys(date);

            Console.WriteLine("Check In Date: " + date);
        }

        // Enter Check Out Date
        public void EnterCheckOutDate(string date)
        {
            IWebElement checkOut = BaseClass.driver.FindElement(
                SearchHotelLocator.CheckOutDate);

            checkOut.Clear();
            checkOut.SendKeys(date);

            Console.WriteLine("Check Out Date: " + date);
        }

        // Select Adults Per Room
        public void SelectAdults(string adults)
        {
            SelectElement select = new SelectElement(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.AdultsPerRoom));

            select.SelectByText(adults);

            Console.WriteLine("Adults Selected: " + adults);
        }

        // Select Children Per Room
        public void SelectChildren(string children)
        {
            SelectElement select = new SelectElement(
                BaseClass.driver.FindElement(
                    SearchHotelLocator.ChildrenPerRoom));

            select.SelectByText(children);

            Console.WriteLine("Children Selected: " + children);
        }

        // Click Search Button
        public void ClickSearchButton()
        {
            BaseClass.driver.FindElement(
                SearchHotelLocator.SearchButton).Click();

            Console.WriteLine("Search Button Clicked!");
        }

        // Complete Search Hotel Process
        public void SearchHotel(
            string location,
            string hotel,
            string roomType,
            string rooms,
            string checkIn,
            string checkOut,
            string adults,
            string children)
        {
            SelectLocation(location);
            SelectHotel(hotel);
            SelectRoomType(roomType);
            SelectNumberOfRooms(rooms);
            EnterCheckInDate(checkIn);
            EnterCheckOutDate(checkOut);
            SelectAdults(adults);
            SelectChildren(children);

            ClickSearchButton();

            Console.WriteLine("Hotel Search Completed!");
        }
    }
}
