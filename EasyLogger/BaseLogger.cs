using System.Collections.Generic;

namespace EasyLogger;

public abstract class BaseLogger
{
    protected readonly Dictionary<LogLevel, string> _logPrefixes = new()
    {
        { LogLevel.Info, "[INFO]" }, { LogLevel.Error, "[ERROR]" }
    };
}