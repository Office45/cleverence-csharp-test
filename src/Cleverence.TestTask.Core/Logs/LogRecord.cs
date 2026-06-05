using System.Globalization;

namespace Cleverence.TestTask.Core.Logs;

/// <summary>
/// A single log entry after parsing, independent of which input format it came from.
/// </summary>
/// <param name="Date">The entry date.</param>
/// <param name="Time">The time-of-day, preserved verbatim from the source (sub-second precision varies between formats).</param>
/// <param name="Level">The normalized logging level.</param>
/// <param name="Method">The calling method, or <see cref="DefaultMethod"/> when the source has none.</param>
/// <param name="Message">The message, preserved verbatim.</param>
public sealed record LogRecord(DateTime Date, string Time, LogLevel Level, string Method, string Message)
{
    /// <summary>Placeholder written when a record carries no calling method.</summary>
    public const string DefaultMethod = "DEFAULT";

    /// <summary>
    /// Renders the record as one tab-separated output line:
    /// <c>Date \t Time \t Level \t Method \t Message</c>.
    /// </summary>
    /// <param name="dateFormat">.NET date format used for the Date column.</param>
    public string ToTsv(string dateFormat) => string.Join(
        '\t',
        Date.ToString(dateFormat, CultureInfo.InvariantCulture),
        Time,
        Level.ToString(),
        Method,
        Message);
}
