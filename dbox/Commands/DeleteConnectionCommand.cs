using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Text.Json;

namespace Commands;

public class DeleteConnectionCommandSettings : CommandSettings
{
    [CommandArgument(0, "<index>")]
    [Description("The index of the connection string to delete")]
    public required int Index { get; init; }
}

public class DeleteConnectionCommand : Command<DeleteConnectionCommandSettings>
{
    public override int Execute(CommandContext context, DeleteConnectionCommandSettings settings, CancellationToken cancellation)
    {
        return 0;
    }
}