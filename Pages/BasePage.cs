using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumAutomationFramework.Utilities;
using SeleniumExtras.WaitHelpers;
using System;
using System.IO;

namespace SeleniumAutomationFramework.Pages
{
    public class BasePage
    {
        protected IWebDriver Driver { get; }
        protected WebDriverWait Wait { get; }

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(ConfigHelper.GetImplicitWait()));
        }

        protected IWebElement WaitForElement(By locator)
        {
            return Wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(locator));
        }

        protected void ClickElement(By locator)
        {
            WaitForElement(locator).Click();
            LoggerHelper.LogInfo($"Clicked element: {locator}");
        }

        protected void EnterText(By locator, string text)
        {
            var element = WaitForElement(locator);
            element.Clear();
            element.SendKeys(text);
            LoggerHelper.LogInfo($"Entered text in {locator}: {text}");
        }

        protected string GetText(By locator)
        {
            return WaitForElement(locator).Text;
        }

        public void TakeScreenshot(string fileName)
        {
            var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
            string path = Path.Combine("Screenshots", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            screenshot.SaveAsFile(path);
            LoggerHelper.LogInfo($"Screenshot saved: {path}");
        }
    }
}