namespace Cleverence.TestTask.Core.Logs;

/// <summary>Canonical logging levels used in the standardized output.</summary>
public enum LogLevel
{
    INFO,
    WARN,
    ERROR,
    DEBUG,
}

/// <summary>Maps the various textual level spellings of the input formats to <see cref="LogLevel"/>.</summary>
public static class LogLevels
{
    /// <summary>
    /// Normalizes a raw level token. Both the long ("INFORMATION", "WARNING")
    /// and the short ("INFO", "WARN") spellings collapse to the canonical value.
    /// </summary>
    public static bool TryParse(string? raw, out LogLevel level)
    {
        switch (raw?.Trim().ToUpperInvariant())
        {
            case "INFO":
            case "INFORMATION":
                level = LogLevel.INFO;
                return true;
            case "WARN":
            case "WARNING":
                level = LogLevel.WARN;
                return true;
            case "ERROR":
                level = LogLevel.ERROR;
                return true;
            case "DEBUG":
                level = LogLevel.DEBUG;
                return true;
            default:
                level = default;
                return false;
        }
    }
}
