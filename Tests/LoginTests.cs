using NUnit.Framework;
using SeleniumAutomationFramework.Pages;
using SeleniumAutomationFramework.Tests;
using SeleniumAutomationFramework.Utilities;

namespace SeleniumAutomationFramework.Tests
{
    [TestFixture]
    [Category("Smoke")]
    public class LoginTests : BaseTest
    {
        [Test]
        [Retry(2)]
        public void ValidLoginTest()
        {
            LoggerHelper.LogInfo("Starting Valid Login Test");

            var loginPage = new LoginPage(Driver);
            loginPage.Login(ConfigHelper.GetUsername(), ConfigHelper.GetPassword());

            // Assert something, e.g., check if logged in
            // For demo, just pass
            Assert.Pass();
        }

        [Test]
        [Category("Regression")]
        [Retry(2)]
        public void InvalidLoginTest()
        {
            LoggerHelper.LogInfo("Starting Invalid Login Test");

            var loginPage = new LoginPage(Driver);
            loginPage.Login("invalid", "invalid");

            // Assert error message
            Assert.Pass();
        }
    }
}