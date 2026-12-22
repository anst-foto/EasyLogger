using System;
using System.Collections.Generic;

namespace EasyLogger;

public class ConsoleLogger : ILogger
{
    private readonly Dictionary<LogLevel, ConsoleColor> _logColors = new()
    {
        {LogLevel.Info, ConsoleColor.Green}, 
        {LogLevel.Error, ConsoleColor.Red}
    };
    private readonly Dictionary<LogLevel, string> _logPrefixes = new()
    {
        {LogLevel.Info, "[INFO]"},
        {LogLevel.Error, "[ERROR]"}
    };
    
    private void Write(LogLevel level, string message)
    {
        Console.ForegroundColor = _logColors[level];
        Console.WriteLine($"{DateTime.Now:d} {_logPrefixes[level]} {message}");
        Console.ResetColor();
    }

    public void Info(string message) => Write(LogLevel.Info, message);
    public void Error(string message) => Write(LogLevel.Error, message);
}