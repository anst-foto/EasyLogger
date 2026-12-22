using System.Collections.Generic;

namespace EasyLogger;

public abstract class BaseLogger
{
    protected readonly Dictionary<LogLevel, string> logPrefixes = new()
    {
        {LogLevel.Info, "[INFO]"},
        {LogLevel.Error, "[ERROR]"}
    };
}