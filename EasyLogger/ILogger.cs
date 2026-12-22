namespace EasyLogger;

public enum LogLevel { Info, Error }

public interface ILogger
{
    public void Info(string message);
    public void Error(string message);
}