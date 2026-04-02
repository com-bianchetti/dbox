using System.ComponentModel;
using DBox.Enums;
using DBox.Factories;
using Spectre.Console.Cli;

namespace DBox.Commands;

public class CreateConnectionCommandSettings : CommandSettings
{
    [CommandArgument(0, "<type>")]
    [Description("The database type, such as postgres, mysql, or sqlserver")]
    public required string Type { get; init; }

    [CommandArgument(1, "<host>")]
    [Description("The database host")]
    public required string Host { get; init; }

    [CommandArgument(2, "<database>")]
    [Description("The database name")]
    public required string Database { get; init; }

    [CommandArgument(3, "<username>")]
    [Description("The database username")]
    public required string Username { get; init; }

    [CommandArgument(4, "<password>")]
    [Description("The database password")]
    public required string Password { get; init; }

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

public class CreateConnectionCommand : Command<CreateConnectionCommandSettings>
{
    public override int Execute(CommandContext context, CreateConnectionCommandSettings settings, CancellationToken cancellation)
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
