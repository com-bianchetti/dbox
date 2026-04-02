using System.ComponentModel;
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

}

public class RestoreCommand : Command<RestoreCommandSettings>
{
    public override int Execute(CommandContext context, RestoreCommandSettings settings, CancellationToken cancellation)
    {
        return 0;
    }
    
}