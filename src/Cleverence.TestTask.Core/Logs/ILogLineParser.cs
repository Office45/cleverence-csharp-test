namespace Cleverence.TestTask.Core.Logs;

/// <summary>
/// Parses a single raw log line of one specific input format into a <see cref="LogRecord"/>.
/// Adding support for a new format is a matter of implementing this interface and
/// registering it with <see cref="LogStandardizer"/> — no existing code changes.
/// </summary>
public interface ILogLineParser
{
    /// <summary>
    /// Attempts to parse <paramref name="line"/>. Returns <c>true</c> and sets
    /// <paramref name="record"/> when the line matches this parser's format and is valid;
    /// otherwise returns <c>false</c>.
    /// </summary>
    bool TryParse(string line, out LogRecord record);
}
