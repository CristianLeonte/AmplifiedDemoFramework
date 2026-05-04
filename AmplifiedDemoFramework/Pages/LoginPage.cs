using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Configuration;
using AmplifiedDemoFramework.Helper;
using AmplifiedDemoFramework.Models;
using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver driver) : base(driver) { }

        private By UserName = By.Id("user-name");
        private By Password = By.Id("password");
        private By LoginBtn = By.Id("login-button");
        public By ErrorMessage = By.CssSelector("h3[data-test='error']");

        public LoginPage Navigate()
        {
            Logger.Info("Navigating to login page");
            Driver.Navigate().GoToUrl(AppConfigReader.BaseUrl);
            return this;
        }

        public void Login(User user)
        {
            Logger.Info($"Logging in with user: {user.Username}");

            Type(UserName, user.Username);
            Type(Password, user.Password);
            Click(LoginBtn);
        }

        public bool IsLoginErrorDisplayed()
        {
            try
            {
                Logger.Info($"Invalid login attempt");
                return WaitForElement(ErrorMessage).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
    }
}
