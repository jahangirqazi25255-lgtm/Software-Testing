
using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Playwright_Page_Object_Model
{
    public class LoginPage
    {
        private readonly IPage _page;
        private readonly ILocator _userName;
        private readonly ILocator _password;
        private readonly ILocator _loginButton;
        private readonly ILocator _errorMessage;

        private readonly string _dataFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "data.json"
        );

        public LoginPage(IPage page)
        {
            _page = page;

            _userName = _page.Locator(LocatorClass.UserName);
            _password = _page.Locator(LocatorClass.Password);
            _loginButton = _page.Locator(LocatorClass.LoginButton);
            _errorMessage = _page.Locator(
    LocatorClass.ExpectedInvalidMessageText
);
        }

        // Navigate To Website
        public async Task NavigateToURL()
        {
            var jsonData = JObject.Parse(
                File.ReadAllText(_dataFilePath)
            );

            string url = jsonData["url"]!.ToString();

            await _page.GotoAsync(url);
        }

        // Valid Login
        public async Task ValidLogin()
        {
            var jsonData = JObject.Parse(
                File.ReadAllText(_dataFilePath)
            );

            string user = jsonData["username"]!.ToString();
            string passcode = jsonData["password"]!.ToString();

            await _userName.FillAsync(user);
            await _password.FillAsync(passcode);
            await _loginButton.ClickAsync();
        }

        // Invalid Login
        public async Task InvalidLogin()
        {
            var jsonData = JObject.Parse(
                File.ReadAllText(_dataFilePath)
            );

            string user = jsonData["invalidusername"]!.ToString();
            string passcode = jsonData["invalidpassword"]!.ToString();

            await _userName.FillAsync(user);
            await _password.FillAsync(passcode);
            await _loginButton.ClickAsync();
        }

        // Get Error Message
        public async Task<string> GetErrorMessage()
        {
            return await _errorMessage.InnerTextAsync();
        }
    }
}
