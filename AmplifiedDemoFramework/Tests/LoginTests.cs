using AmplifiedDemoFramework.Pages;
using AmplifiedDemoFramework.Driver;
using AmplifiedDemoFramework.Base;
using AmplifiedDemoFramework.Configuration;
using AmplifiedDemoFramework.TestData;

namespace AmplifiedDemoFramework.Tests
{
    public class LoginTests : BaseTest
    {

        [Test]
        public void Login_SauceDemo_Success()
        {
            loginPage.Navigate();
            loginPage.Login(Users.ValidUser());

            Assert.That(DriverManager.Driver.Url, Does.Contain("inventory"));
        }

        [Test]
        public void Login_SauceDemo_Fail()
        {
            loginPage.Navigate();
            loginPage.Login(Users.InvalidUser());

            Assert.True(loginPage.IsLoginErrorDisplayed(), "Expected login error message to be displayed, but it was not.");
        }
    }
}
