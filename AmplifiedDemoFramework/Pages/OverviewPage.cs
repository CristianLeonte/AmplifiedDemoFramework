using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Helper;
using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Pages
{
    public class OverviewPage : BasePage
    {
        public OverviewPage(IWebDriver driver) : base(driver) { }

        private By FinishButton = By.Id("finish");

        public void FinishOrder()
        {
            Logger.Info($"Finishing the order");
            Click(FinishButton);
        }
    }
}