using System.ComponentModel;
using DBox.Enums;
using DBox.Factories;
using Spectre.Console.Cli;

namespace DBox.Commands;

public class RestoreCommandSettings : CommandSettings
{
    [CommandArgument(0, "connection")]
    [Description("The connection string used to connect to the database")]
    public required string ConnectionString { get; init; }

    [CommandArgument(1, "file_path")]
    [Description("File path resulted by the backup")]
    public required string FilePath { get; init; }

    [CommandOption("--verbose")]
    [Description("Enable verbose logging")]
    public bool Verbose { get; init; }

    [CommandOption("--log-level")]
    [Description("Set the logging level")]
    public LoggingLevel? LogLevel { get; init; }

    [CommandOption("--log-file")]
    [Description("Write logs to the specified file")]
    public string? LogFile { get; init; }

    [CommandOption("--log-interval")]
    [Description("Set the log file rolling interval")]
    public LoggingInterval? LogInterval { get; init; }

    [CommandOption("--no-console")]
    [Description("Disable console logging")]
    public bool NoConsole { get; init; }

    [CommandOption("--retained-file-count-limit")]
    [Description("Set the maximum number of retained log files")]
    public int? RetainedFileCountLimit { get; init; }
}

public class RestoreCommand : Command<RestoreCommandSettings>
{
    public override int Execute(CommandContext context, RestoreCommandSettings settings, CancellationToken cancellation)
    {
        _ = LogFactory.Create(
            settings.Verbose,
            settings.LogLevel,
            settings.LogFile,
            settings.LogInterval,
            settings.NoConsole,
            settings.RetainedFileCountLimit);

        return 0;
    }
}
