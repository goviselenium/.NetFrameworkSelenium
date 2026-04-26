using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomationFramework.Drivers;
using SeleniumAutomationFramework.Utilities;
using Serilog;
using System;
using System.IO;

namespace SeleniumAutomationFramework.Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.Fixtures)]
    public class BaseTest
    {
        protected IWebDriver Driver { get; private set; }

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            LoggerHelper.LogInfo("Starting test suite setup.");
        }

        [SetUp]
        public void Setup()
        {
            Driver = DriverFactory.CreateDriver();
            Driver.Navigate().GoToUrl(ConfigHelper.GetBaseUrl());
            LoggerHelper.LogInfo($"Navigated to {ConfigHelper.GetBaseUrl()}");
        }

        [TearDown]
        public void TearDown()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                TakeScreenshotOnFailure();
            }
            Driver?.Quit();
            Driver?.Dispose();
            LoggerHelper.LogInfo("Test teardown completed.");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            Log.CloseAndFlush();
        }

        private void TakeScreenshotOnFailure()
        {
            try
            {
                var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
                string fileName = $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                string path = Path.Combine("Screenshots", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                screenshot.SaveAsFile(path);
                TestContext.AddTestAttachment(path);
                LoggerHelper.LogError($"Screenshot on failure: {path}");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"Failed to take screenshot: {ex.Message}");
            }
        }
    }
}