
using OpenQA.Selenium;

namespace HotelAutomation.Locator
{
    public class LoginLocator
    {
        // Login Page Locators

        public static By Username =
            By.XPath("//input[@id='username']");

        public static By Password =
            By.XPath("//input[@id='password']");

        public static By LoginButton =
            By.XPath("//input[@id='login']");
    }
}
