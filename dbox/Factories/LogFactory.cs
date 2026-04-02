using DBox.Enums;
using DBox.Models;

namespace DBox.Factories;

public static class LogFactory
{
    public static LoggingConfig Create(
        bool verbose = false,
        LoggingLevel? logLevel = null,
        string? logFile = null,
        LoggingInterval? logInterval = null,
        bool noConsole = false,
        int? retainedFileCountLimit = null)
    {
        var level = logLevel ?? (verbose ? LoggingLevel.Verbose : LoggingLevel.Information);
        var interval = logInterval ?? LoggingInterval.Infinite;

        return new LoggingConfig(
            level,
            interval,
            logFile,
            !noConsole,
            retainedFileCountLimit);
    }
}
