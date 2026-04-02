namespace DBox.Interfaces;

public interface ILoggingService
{
    public void LogInfo(string message);
    public void LogError(string message);
    public void LogWarning(string message);

}