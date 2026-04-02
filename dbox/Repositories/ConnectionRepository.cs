using System.Text.Json;
using DBox.Interfaces;
using DBox.Models;

namespace DBox.Repositories;

public class ConnectionRepository : IConnectionRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly Dictionary<string, List<DatabaseConfig>> _connectionsCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _cacheLock = new();

    public async Task<IReadOnlyList<DatabaseConfig>> ListConnections(string filePath = "dbox_config.json")
    {
        var normalizedPath = NormalizePath(filePath);

        lock (_cacheLock)
        {
            if (_connectionsCache.TryGetValue(normalizedPath, out var cachedConnections))
            {
                return cachedConnections.ToList();
            }
        }

        var connections = await ReadConnectionsFromFileAsync(filePath);

        lock (_cacheLock)
        {
            _connectionsCache[normalizedPath] = connections.ToList();
        }

        return connections;
    }

    public async Task RemoveConnection(int index, string filePath = "dbox_config.json")
    {
        var normalizedPath = NormalizePath(filePath);
        var connections = (await ListConnections(filePath)).ToList();

        if (index < 0 || index >= connections.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Connection index is out of range.");
        }

        connections.RemoveAt(index);
        await WriteConnectionsAsync(filePath, connections);

        lock (_cacheLock)
        {
            _connectionsCache[normalizedPath] = connections;
        }
    }

    public async Task SaveConnection(DatabaseConfig config, string filePath = "dbox_config.json")
    {
        var normalizedPath = NormalizePath(filePath);
        var connections = (await ListConnections(filePath)).ToList();
        connections.Add(config with
        {
            ConnectionString = BuildConnectionString(config)
        });

        await WriteConnectionsAsync(filePath, connections);

        lock (_cacheLock)
        {
            _connectionsCache[normalizedPath] = connections;
        }
    }

    private static async Task<List<DatabaseConfig>> ReadConnectionsFromFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        var json = await File.ReadAllTextAsync(filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<DatabaseConfig>>(json, JsonOptions) ?? [];
    }

    private static async Task WriteConnectionsAsync(string filePath, IReadOnlyCollection<DatabaseConfig> connections)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(connections, JsonOptions);
        await File.WriteAllTextAsync(filePath, json);
    }

    private static string BuildConnectionString(DatabaseConfig config)
    {
        var type = config.Type.Trim().ToLowerInvariant();

        return type switch
        {
            "postgres" or "postgresql" =>
                $"Host={config.Host};Database={config.Database};Username={config.Username};Password={config.Password}",
            "mysql" =>
                $"Server={config.Host};Database={config.Database};User ID={config.Username};Password={config.Password}",
            "mongodb" =>
                $"mongodb://{config.Username}:{config.Password}@{config.Host}/{config.Database}",
            "sqlserver" or "mssql" or "sql server" =>
                $"Server={config.Host};Database={config.Database};User Id={config.Username};Password={config.Password}",
            "sqlite" =>
                $"Data Source={config.Database}",
            _ =>
                $"Host={config.Host};Database={config.Database};Username={config.Username};Password={config.Password}"
        };
    }

    private static string NormalizePath(string filePath)
    {
        return Path.GetFullPath(filePath);
    }
}
