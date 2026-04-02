using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Text.Json;

namespace Commands;

public class ListConnectionCommandSettings : CommandSettings
{
}

public class ListConnectionCommand : Command<ListConnectionCommandSettings>
{
    public override int Execute(CommandContext context, ListConnectionCommandSettings settings, CancellationToken cancellation)
    {
        return 0;
    }
}