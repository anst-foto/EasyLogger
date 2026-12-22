namespace EasyLogger;

public enum LogLevel { Info, Error }

public interface ILogger
{
    void Info(string message);
    void Error(string message);
}