using System.Globalization;
using System.Text.RegularExpressions;

namespace Cleverence.TestTask.Core.Logs;

/// <summary>
/// Parser for input Format 1, e.g.:
/// <code>10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'</code>
/// Layout: <c>dd.MM.yyyy HH:mm:ss.fff LEVEL message</c>. This format has no calling method.
/// </summary>
public sealed partial class Format1LogParser : ILogLineParser
{
    private const string DateFormat = "dd.MM.yyyy";

    public bool TryParse(string line, out LogRecord record)
    {
        record = null!;
        if (line is null)
        {
            return false;
        }

        var match = LineRegex().Match(line.TrimEnd());
        if (!match.Success)
        {
            return false;
        }

        if (!DateTime.TryParseExact(
                match.Groups["date"].Value,
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
        {
            return false;
        }

        if (!LogLevels.TryParse(match.Groups["level"].Value, out var level))
        {
            return false;
        }

        record = new LogRecord(
            date,
            match.Groups["time"].Value,
            level,
            LogRecord.DefaultMethod,
            match.Groups["message"].Value);
        return true;
    }

    [GeneratedRegex(
        @"^(?<date>\d{2}\.\d{2}\.\d{4})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d+)\s+(?<level>[A-Za-z]+)\s+(?<message>.*)$",
        RegexOptions.Compiled)]
    private static partial Regex LineRegex();
}
