# Selenium Automation Framework

This is a scalable, enterprise-grade automation framework built with .NET, NUnit, and Selenium WebDriver, integrated with Azure DevOps CI/CD.

## Features

- Page Object Model (POM)
- Cross-browser support (Chrome, Edge)
- Headless execution
- Parallel test execution
- Retry mechanism
- Logging with Serilog
- Screenshot capture on failure
- Environment-based configuration
- Azure DevOps CI/CD integration

## Folder Structure

```
├── Config/
│   └── appsettings.json          # Configuration settings
├── Drivers/
│   └── DriverFactory.cs          # WebDriver factory
├── Pages/
│   ├── BasePage.cs               # Base page class
│   └── LoginPage.cs              # Sample page
├── Tests/
│   ├── BaseTest.cs               # Base test class
│   └── LoginTests.cs             # Sample tests
├── Utilities/
│   ├── ConfigHelper.cs           # Configuration helper
│   └── LoggerHelper.cs           # Logging helper
├── .azure-pipelines.yml          # CI/CD pipeline
└── README.md
```

## Setup

1. Clone the repository
2. Restore NuGet packages: `dotnet restore`
3. Update `Config/appsettings.json` with your settings
4. Run tests: `dotnet test`

## Configuration

Edit `Config/appsettings.json` to configure:
- Browser (Chrome/Edge)
- Environment (Dev/QA/UAT/Prod)
- Timeouts
- Credentials
- Logging

## Running Tests

- Run all tests: `dotnet test`
- Run specific category: `dotnet test --filter Category=Smoke`
- Run in headless mode: Update `appsettings.json`

## CI/CD

The framework includes an Azure DevOps pipeline that:
- Builds the project
- Runs tests with filtering
- Publishes test results
- Archives logs and screenshots

## Best Practices

- Use explicit waits (WebDriverWait)
- Avoid Thread.Sleep
- Keep tests independent
- Use meaningful test names
- Capture screenshots on failure