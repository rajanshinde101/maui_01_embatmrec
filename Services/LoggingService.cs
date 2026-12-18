using Serilog;
using Microsoft.Maui.Storage;

namespace EmberATMReconMobile.Services;

public static class LoggingService
{
    public static string LogDirectory { get; private set; } = "";

    public static void Initialize()
    {
        LogDirectory = Path.Combine(
            FileSystem.Current.AppDataDirectory,
            "Logs");

        Directory.CreateDirectory(LogDirectory);

        System.Diagnostics.Debug.WriteLine($"SERILOG DIRECTORY: {LogDirectory}");

        System.Diagnostics.Debug.WriteLine($"DIRECTORY EXISTS: {Directory.Exists(LogDirectory)}");

        Serilog.Log.Information(
            "Testing Serilog file logging");

        string logFilePath = Path.Combine(
            LogDirectory,
            "EmberATMReconMobile-.log");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                logFilePath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                fileSizeLimitBytes: 5 * 1024 * 1024,
                rollOnFileSizeLimit: true,
                shared: false)
            .CreateLogger();

        Log.Information("Application logging initialized");

        Log.Information(
            "Log directory: {LogDirectory}",
            LogDirectory);
    }
}