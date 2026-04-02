using DBox.Interfaces;
using DBox.Enums;
using DBox.Models;
using Serilog;
using Serilog.Events;

namespace DBox.Services;

public class SerilogLoggingService : ILoggingService, IDisposable
{
    public SerilogLoggingService(LoggingConfig config)
    {
        var minimumLevel = MapLevel(config.Level);
        var loggerConfiguration = new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel);

        loggerConfiguration = loggerConfiguration.WriteTo.Console(
            restrictedToMinimumLevel: config.ConsoleEnabled ? minimumLevel : LogEventLevel.Fatal);

        if (!string.IsNullOrWhiteSpace(config.LogFile))
        {
            loggerConfiguration = loggerConfiguration.WriteTo.File(
                path: config.LogFile,
                rollingInterval: MapRollingInterval(config.Interval),
                retainedFileCountLimit: config.RetainedFileCountLimit);
        }

        Log.Logger = loggerConfiguration.CreateLogger();
    }

    public void LogError(string message)
    {
        Log.Error(message);
    }

    public void LogInfo(string message)
    {
        Log.Information(message);
    }

    public void LogWarning(string message)
    {
        Log.Warning(message);
    }

    private static LogEventLevel MapLevel(LoggingLevel level) => level switch
    {
        LoggingLevel.Verbose => LogEventLevel.Verbose,
        LoggingLevel.Debug => LogEventLevel.Debug,
        LoggingLevel.Information => LogEventLevel.Information,
        LoggingLevel.Warning => LogEventLevel.Warning,
        LoggingLevel.Error => LogEventLevel.Error,
        LoggingLevel.Fatal => LogEventLevel.Fatal,
        _ => LogEventLevel.Information
    };

    private static RollingInterval MapRollingInterval(LoggingInterval interval) => interval switch
    {
        LoggingInterval.Infinite => RollingInterval.Infinite,
        LoggingInterval.Year => RollingInterval.Year,
        LoggingInterval.Month => RollingInterval.Month,
        LoggingInterval.Day => RollingInterval.Day,
        LoggingInterval.Hour => RollingInterval.Hour,
        LoggingInterval.Minute => RollingInterval.Minute,
        _ => RollingInterval.Infinite
    };

    public void Dispose()
    {
        Log.CloseAndFlush();
    }
}
