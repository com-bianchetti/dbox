using Spectre.Console.Cli;

namespace DBox.Commands;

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