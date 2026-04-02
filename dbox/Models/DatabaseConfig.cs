namespace DBox.Models;

public record DatabaseConfig
{
    public required string Type { get; init; }
    public required string Host { get; init; }
    public required string Database { get; init; }
    public required string Username { get; init; }
    public required string Password { get; init; }
    public string ConnectionString { get; init; } = string.Empty;
}
