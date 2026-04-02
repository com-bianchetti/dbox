using System.ComponentModel;
using Spectre.Console.Cli;
using Spectre.Console;
using System.Text.Json;

namespace Commands;

public class CreateConnectionCommandSettings : CommandSettings
{
    [CommandArgument(0, "<host>")]
    [Description("The database host")]
    public required string Host { get; init; }

    [CommandArgument(1, "<database>")]
    [Description("The database name")]
    public required string Database { get; init; }

    [CommandArgument(2, "<username>")]
    [Description("The database username")]
    public required string Username { get; init; }

    [CommandArgument(3, "<password>")]
    [Description("The database password")]
    public required string Password { get; init; }
}

public class CreateConnectionCommand : Command<CreateConnectionCommandSettings>
{
    public override int Execute(CommandContext context, CreateConnectionCommandSettings settings, CancellationToken cancellation)
    {
        return 0;
    }
    
}