using AmplifiedDemoFramework.Driver;
using AmplifiedDemoFramework.Helper;
using AmplifiedDemoFramework.Pages;
using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Base
{
    public class BaseTest
    {
        protected LoginPage loginPage;
        protected InventoryPage inventoryPage;
        protected CartPage cartPage;
        protected CheckoutPage checkoutPage;
        protected OverviewPage overviewPage;
        protected CheckoutCompletePage checkoutCompletePage;

        [SetUp]
        public void Setup()
        {
            Logger.Info("Initializing WebDriver");
            DriverManager.Driver = Driver.Driver.CreateDriver();

            loginPage = new LoginPage(DriverManager.Driver);
            inventoryPage = new InventoryPage(DriverManager.Driver);
            cartPage = new CartPage(DriverManager.Driver);
            checkoutPage = new CheckoutPage(DriverManager.Driver);
            overviewPage = new OverviewPage(DriverManager.Driver);
            checkoutCompletePage = new CheckoutCompletePage(DriverManager.Driver);
        }

        [TearDown]
        public void TearDown()
        {
            Logger.Info("Closing browser");

            if (TestContext.CurrentContext.Result.FailCount > 0)
            {
                Logger.Error("Test failed. Taking a screenshot.");
                var screenshot = ((ITakesScreenshot)DriverManager.Driver).GetScreenshot();
                screenshot.SaveAsFile($"Reports/{TestContext.CurrentContext.Test.Name}.png");
            }

            DriverManager.Quit();
        }
    }
}
