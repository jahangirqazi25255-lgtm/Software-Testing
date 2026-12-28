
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
    [AllureFeature("Login")]
    public class LoginTest : BaseClass
    {
        [Test]
        [AllureStory("Valid Login")]
        [AllureDescription("Verify that a user can log in successfully using valid credentials.")]
        public void VerifyLogin()
        {
            Console.WriteLine("Login Test Started");

            LoginPage login = new LoginPage();

            // Step 1: Enter Username
            login.EnterUsername("jahangir");

            // Step 2: Enter Password
            login.EnterPassword("CQ90ID");

            Console.WriteLine("Username and Password Entered");

            // Step 3: Click Login Button
            login.ClickLoginButton();

            // Step 4: Wait for Search Hotel Page
            WebDriverWait wait = new WebDriverWait(
                BaseClass.driver,
                TimeSpan.FromSeconds(15)
            );

            try
            {
                wait.Until(driver =>
                    driver.Url.Contains("SearchHotel")
                );

                Console.WriteLine("Login Successful!");
                Console.WriteLine(
                    "Current URL: " + BaseClass.driver.Url
                );

                // Step 5: Verify Login
                Assert.That(
                    BaseClass.driver.Url,
                    Does.Contain("SearchHotel"),
                    "Login Verification Failed!"
                );
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Login Failed!");

                Console.WriteLine(
                    "Current URL: " + BaseClass.driver.Url
                );

                Console.WriteLine(
                    "Page Message: " +
                    BaseClass.driver.FindElement(
                        By.TagName("body")
                    ).Text
                );

                Assert.Fail(
                    "Login was not successful. Check credentials and page message."
                );
            }
        }
    }
}
