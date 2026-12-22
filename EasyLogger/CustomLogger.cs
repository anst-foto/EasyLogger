namespace EasyLogger;

public delegate void Log(LogLevel level, string message);

public class CustomLogger : BaseLogger, ILogger
{
    private readonly Log _log;

    public CustomLogger(Log log)
    {
        _log = log;
    }

    public void Info(string message) => _log(LogLevel.Info, message);
    public void Error(string message) => _log(LogLevel.Error, message);
}