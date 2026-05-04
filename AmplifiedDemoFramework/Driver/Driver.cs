using AmplifiedDemoFramework.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AmplifiedDemoFramework.Driver
{
    public class Driver
    {
        public static IWebDriver CreateDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            if (AppConfigReader.Headless)
            {
                options.AddArgument("--headless");
            }

            return new ChromeDriver(options);
        }
    }
}
