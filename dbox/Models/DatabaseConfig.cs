namespace DBox.Models;

public record DatabaseConfig(
    string Type, 
    string Host, 
    string Database, 
    string Username, 
    string Password, 
    string ConnectionString = ""
);
