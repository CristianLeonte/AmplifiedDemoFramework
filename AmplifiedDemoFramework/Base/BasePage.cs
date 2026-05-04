using AmplifiedDemoFramework.Configuration;
using AmplifiedDemoFramework.Helper;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AmplifiedDemoFramework.Base
{
    public class BasePage
    {
        protected IWebDriver Driver;
        protected WebDriverWait Wait;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(AppConfigReader.ExplicitWait));
        }

        protected IWebElement WaitForElement(By locator)
        {
            return Wait.Until(d => d.FindElement(locator));
        }

        protected void Click(By locator)
        {
            try
            {
                Logger.Info("Clicking element" + locator);
                WaitForElement(locator).Click();
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to click Login button: {ex.Message}");
                throw;
            }
            
        }

        protected void Type(By locator, string text)
        {
            var element = WaitForElement(locator);
            element.Clear();
            element.SendKeys(text);
        }
    }
}
