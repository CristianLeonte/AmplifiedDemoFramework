using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Helper;
using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Pages
{
    public class CartPage : BasePage
    {
        public CartPage(IWebDriver driver) : base(driver) { }

        private By CheckoutButton = By.Id("checkout");

        public void NavigateToCheckoutPage()
        {
            Logger.Info($"Navigating to checkout page");
            Click(CheckoutButton);
        }
    }
}
