using DBox.Models;

namespace DBox.Interfaces;

public interface IConnectionRepository
{
    public Task SaveConnection(DatabaseConfig config, string filePath = "dbox_config.json");

    public Task<IReadOnlyList<DatabaseConfig>> ListConnections(string filePath = "dbox_config.json");

    public Task RemoveConnection(int index, string filePath = "dbox_config.json");
}
