using System.ComponentModel;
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
}

public class CreateConnectionCommand : Command<CreateConnectionCommandSettings>
{
    public override int Execute(CommandContext context, CreateConnectionCommandSettings settings, CancellationToken cancellation)
    {
        return 0;
    }
    
}
