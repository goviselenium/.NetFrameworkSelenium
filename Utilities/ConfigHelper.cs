using Microsoft.Extensions.Configuration;
using System.IO;

namespace SeleniumAutomationFramework.Utilities
{
    public static class ConfigHelper
    {
        private static IConfiguration _configuration;

        static ConfigHelper()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(Path.Combine("Config", "appsettings.json"), optional: false, reloadOnChange: true);

            _configuration = builder.Build();
        }

        public static string GetBrowser() => _configuration["TestSettings:Browser"];
        public static bool IsHeadless() => bool.Parse(_configuration["TestSettings:Headless"] ?? "false");
        public static string GetEnvironment() => _configuration["TestSettings:Environment"];
        public static string GetBaseUrl() => _configuration[$"Environments:{GetEnvironment()}:BaseUrl"];
        public static int GetImplicitWait() => int.Parse(_configuration["TestSettings:ImplicitWait"] ?? "10");
        public static int GetPageLoadTimeout() => int.Parse(_configuration["TestSettings:PageLoadTimeout"] ?? "30");
        public static int GetScriptTimeout() => int.Parse(_configuration["TestSettings:ScriptTimeout"] ?? "30");
        public static int GetRetryCount() => int.Parse(_configuration["TestSettings:RetryCount"] ?? "2");
        public static string GetUsername() => _configuration["Credentials:Username"];
        public static string GetPassword() => _configuration["Credentials:Password"];
        public static string GetLogLevel() => _configuration["Logging:LogLevel"];
        public static string GetLogFilePath() => _configuration["Logging:LogFilePath"];
    }
}