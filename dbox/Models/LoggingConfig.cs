using DBox.Enums;

namespace DBox.Models;

public record LoggingConfig(
    LoggingLevel Level,
    LoggingInterval Interval,
    string? LogFile = null,
    bool ConsoleEnabled = true,
    int? RetainedFileCountLimit = null
);
