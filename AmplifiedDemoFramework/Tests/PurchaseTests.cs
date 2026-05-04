using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Driver;
using AmplifiedDemoFramework.Pages;
using AmplifiedDemoFramework.TestData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmplifiedDemoFramework.Tests
{
    public class PurchaseTests : BaseTest
    {
        [Test]
        public void Purchase_Products()
        {
            loginPage.Navigate();
            loginPage.Login(Users.ValidUser());

            Assert.That(DriverManager.Driver.Url, Does.Contain("inventory"));

            inventoryPage.AddProductsToCart("Backpack");
            inventoryPage.AddProductsToCart("Bike");
            inventoryPage.NavigateToCart();

            cartPage.NavigateToCheckoutPage();

            checkoutPage.FillInformationAndContinue("John", "Doe", "12345");

            overviewPage.FinishOrder();

            Assert.IsTrue(checkoutCompletePage.IsOrderCompleted(), "Order was not completed successfully.");

        }
    }
}
