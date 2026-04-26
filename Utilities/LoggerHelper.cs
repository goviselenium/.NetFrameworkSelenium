using Serilog;
using System;
using System.IO;

namespace SeleniumAutomationFramework.Utilities
{
    public static class LoggerHelper
    {
        static LoggerHelper()
        {
            string logFilePath = ConfigHelper.GetLogFilePath();
            string logDirectory = Path.GetDirectoryName(logFilePath);
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }

        public static void LogInfo(string message) => Log.Information(message);
        public static void LogError(string message) => Log.Error(message);
        public static void LogWarning(string message) => Log.Warning(message);
        public static void LogDebug(string message) => Log.Debug(message);
    }
}