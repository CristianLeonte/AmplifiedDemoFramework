using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Helper;
using OpenQA.Selenium;

namespace AmplifiedDemoFramework.Pages
{
    public class InventoryPage : BasePage
    {
        public InventoryPage(IWebDriver driver) : base(driver) { }

        private By BackPackButton = By.Id("add-to-cart-sauce-labs-backpack");
        private By BikeButton = By.Id("add-to-cart-sauce-labs-bike-light");
        private By CartButton = By.Id("shopping_cart_container");

        public void AddProductsToCart(string productName)
        {
            Logger.Info($"Adding products to cart");

            switch (productName)
            {
                case "BackPack":
                    Click(BackPackButton);
                    break;
                case "Bike":
                    Click(BikeButton);
                    break;
                default:
                    Logger.Error($"Product {productName} not found");
                    return;
            }
        }

        public void NavigateToCart()
        {
            Logger.Info($"Navigating to cart page");
            Click(CartButton);
        }
    }
}
