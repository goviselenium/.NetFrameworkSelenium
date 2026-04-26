using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace SeleniumAutomationFramework.Drivers
{
    public static class DriverFactory
    {
        public static IWebDriver CreateDriver()
        {
            var browser = Utilities.ConfigHelper.GetBrowser();
            var headless = Utilities.ConfigHelper.IsHeadless();

            IWebDriver driver = browser.ToLower() switch
            {
                "chrome" => CreateChromeDriver(headless),
                "edge" => CreateEdgeDriver(headless),
                _ => throw new NotSupportedException($"Browser {browser} is not supported.")
            };

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Utilities.ConfigHelper.GetImplicitWait());
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Utilities.ConfigHelper.GetPageLoadTimeout());
            driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(Utilities.ConfigHelper.GetScriptTimeout());

            return driver;
        }

        private static IWebDriver CreateChromeDriver(bool headless)
        {
            var options = new ChromeOptions();
            if (headless)
            {
                options.AddArgument("--headless");
            }
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            return new ChromeDriver(options);
        }

        private static IWebDriver CreateEdgeDriver(bool headless)
        {
            // For Edge, we can use ChromeDriver with Edge options or WebDriverManager
            // For simplicity, using Chrome for now
            var options = new ChromeOptions();
            options.BinaryLocation = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"; // Adjust path
            if (headless)
            {
                options.AddArgument("--headless");
            }
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            return new ChromeDriver(options);
        }
    }
}