
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HotelAutomation.Base;
using HotelAutomation.Locator;

namespace HotelAutomation.Pages
{
    public class LoginPage
    {
        // Enter Username
        public void EnterUsername(string username)
        {
            Console.WriteLine("Entering Username...");

            IWebElement usernameField =
                BaseClass.driver.FindElement(LoginLocator.Username);

            usernameField.Clear();
            usernameField.SendKeys(username);

            Console.WriteLine("Username Entered Successfully!");
        }

        // Enter Password
        public void EnterPassword(string password)
        {
            Console.WriteLine("Entering Password...");

            IWebElement passwordField =
                BaseClass.driver.FindElement(LoginLocator.Password);

            passwordField.Clear();
            passwordField.SendKeys(password);

            Console.WriteLine("Password Entered Successfully!");
        }

        // Click Login Button
        public void ClickLoginButton()
        {
            Console.WriteLine("Checking Login Button...");

            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(10)
            );

            IWebElement button = wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(
                    LoginLocator.LoginButton
                );

                if (element.Displayed && element.Enabled)
                {
                    return element;
                }

                throw new NoSuchElementException(
                    "Login button is not ready!"
                );
            });

            Console.WriteLine("Login Button Found!");

            button.Click();

            Console.WriteLine("Login Button Clicked Successfully!");
        }

        // Complete Login Process
        public void Login(string username, string password)
        {
            Console.WriteLine("Login Process Started");

            EnterUsername(username);

            EnterPassword(password);

            ClickLoginButton();

            Console.WriteLine("Login Process Completed");
        }
    }
}
