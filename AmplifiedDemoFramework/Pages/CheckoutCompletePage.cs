using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Helper;
using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Pages
{
    public class CheckoutCompletePage : BasePage
    {
        public CheckoutCompletePage(IWebDriver driver) : base(driver) { }

        private By CheckoutCompleteContainer = By.Id("checkout_complete_container");
        private By BackToProductsButton = By.Id("back-to-products");

        public bool IsOrderCompleted()
        {
            try
            {
                Logger.Info($"Order is completed");
                return WaitForElement(CheckoutCompleteContainer).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public void NavigateBackToProducts()
        {
            Logger.Info($"Navigating back to products page");
            Click(BackToProductsButton);
        }
    }
}