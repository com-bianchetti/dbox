using System.ComponentModel;
using DBox.Enums;
using DBox.Factories;
using Spectre.Console.Cli;

namespace DBox.Commands;

public class DeleteConnectionCommandSettings : CommandSettings
{
    [CommandArgument(0, "<index>")]
    [Description("The index of the connection string to delete")]
    public required int Index { get; init; }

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

public class DeleteConnectionCommand : Command<DeleteConnectionCommandSettings>
{
    public override int Execute(CommandContext context, DeleteConnectionCommandSettings settings, CancellationToken cancellation)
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
