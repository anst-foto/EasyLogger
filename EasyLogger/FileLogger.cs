using System;
using System.IO;

namespace EasyLogger;

public class FileLogger : BaseLogger, ILogger
{
    private readonly string _filePath;

    public FileLogger(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл не существует", filePath);
        }

        _filePath = filePath;
    }

    private void WriteToFile(LogLevel level, string message)
    {
        string logMessage = $"{DateTime.Now} [{_logPrefixes[level]}] {message}";
        File.AppendAllText(_filePath, logMessage + Environment.NewLine);
    }

    public void Info(string message)
    {
        WriteToFile(LogLevel.Info, message);
    }

    public void Error(string message)
    {
        WriteToFile(LogLevel.Error, message);
    }
}