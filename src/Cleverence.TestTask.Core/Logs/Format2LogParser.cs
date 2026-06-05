using System.Globalization;
using System.Text.RegularExpressions;

namespace Cleverence.TestTask.Core.Logs;

/// <summary>
/// Parser for input Format 2, e.g.:
/// <code>2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'</code>
/// Layout: <c>yyyy-MM-dd HH:mm:ss.ffff| LEVEL|threadId|method| message</c>.
/// The numeric field between the level and the method (thread id) is not part of
/// the standardized output and is ignored.
/// </summary>
public sealed partial class Format2LogParser : ILogLineParser
{
    private const string DateFormat = "yyyy-MM-dd";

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

        var method = match.Groups["method"].Value.Trim();
        if (method.Length == 0)
        {
            method = LogRecord.DefaultMethod;
        }

        record = new LogRecord(
            date,
            match.Groups["time"].Value,
            level,
            method,
            match.Groups["message"].Value);
        return true;
    }

    [GeneratedRegex(
        @"^(?<date>\d{4}-\d{2}-\d{2})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d+)\|\s*(?<level>[A-Za-z]+)\|(?<thread>\d+)\|(?<method>[^|]*)\|\s?(?<message>.*)$",
        RegexOptions.Compiled)]
    private static partial Regex LineRegex();
}
