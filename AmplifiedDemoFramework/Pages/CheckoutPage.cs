using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Helper;
using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Pages
{
    public class CheckoutPage : BasePage
    {
        public CheckoutPage(IWebDriver driver) : base(driver) { }

        private By FirstName = By.Id("first-name");
        private By LastName = By.Id("last-name");
        private By PostalCode = By.Id("postal-code");
        private By ContinueButton = By.Id("continue");

        public void FillInformationAndContinue(string firstName, string lastName, string postCode)
        {
            Logger.Info($"Filling in necessary information");
            Type(FirstName, firstName);
            Type(LastName, firstName);
            Type(PostalCode, firstName);

            Logger.Info($"Navigating to overview page");
            Click(ContinueButton);
        }
    }
}
