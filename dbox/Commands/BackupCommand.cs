using System.ComponentModel;
using Spectre.Console.Cli;

namespace DBox.Commands;

public class BackupCommandSettings : CommandSettings
{

    [CommandArgument(0, "connection")]
    [Description("The connection string used to connect to the database")]
    public required string ConnectionString { get; init; }


    [CommandArgument(1, "[file_path]")]
    [Description("File path resulted by the backup")]
    [DefaultValue("backup.db")]
    public string FilePath { get; init; } = "backup.db";

}

public class BackupCommand : Command<BackupCommandSettings>
{
    public override int Execute(CommandContext context, BackupCommandSettings settings, CancellationToken cancellation)
    {
        return 0;
    }
    
}