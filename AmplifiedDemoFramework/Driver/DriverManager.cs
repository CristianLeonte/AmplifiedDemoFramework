using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Driver
{
    public static class DriverManager
    {
        private static ThreadLocal<IWebDriver> _driver = new();

        public static IWebDriver Driver
        {
            get => _driver.Value;
            set => _driver.Value = value;
        }

        public static void Quit()
        {
            if (_driver.Value != null)
            {
                _driver.Value.Quit();
                _driver.Value.Dispose();
                _driver.Value = null;
            }
        }
    }
}
