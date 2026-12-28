
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace HotelAutomation.Base
{
    public class BaseClass
    {
        public static IWebDriver driver = null!;

        private bool keepBrowserOpen = true;

        [SetUp]
        public void StartBrowser()
        {
            Console.WriteLine("Test Started");

            driver = new ChromeDriver();

            Console.WriteLine("Chrome Opened");

            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl(
                "https://adactinhotelapp.com"
            );

            Console.WriteLine("Website Opened");
        }

        [TearDown]
        public void CloseBrowser()
        {
            Console.WriteLine("Test Completed");

            if (!keepBrowserOpen && driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null!;
            }
            else
            {
                Console.WriteLine(
                    "Browser kept open for debugging."
                );
            }
        }
    }
}
