namespace Cleverence.TestTask.Core.Logs;

/// <summary>
/// Задача 3. Converts log entries written in any of the supported input formats
/// into a single standardized tab-separated representation. Lines that match no
/// parser (or fail validation) are treated as "problems" and routed unchanged to
/// a separate output, as required by the task.
/// </summary>
public sealed class LogStandardizer
{
    /// <summary>
    /// Output date format.
    ///
    /// NOTE (spec ambiguity): the task text states the output date should be
    /// "DD-MM-YYYY", yet every provided example output shows "2025-03-10"
    /// (i.e. yyyy-MM-dd). The concrete examples win here, so the default matches
    /// them. To follow the textual rule instead, construct the standardizer with
    /// <c>new LogStandardizer("dd-MM-yyyy")</c>.
    /// </summary>
    public const string DefaultOutputDateFormat = "yyyy-MM-dd";

    private readonly IReadOnlyList<ILogLineParser> _parsers;
    private readonly string _outputDateFormat;

    public LogStandardizer(string outputDateFormat = DefaultOutputDateFormat)
        : this(outputDateFormat, new ILogLineParser[] { new Format1LogParser(), new Format2LogParser() })
    {
    }

    public LogStandardizer(string outputDateFormat, IReadOnlyList<ILogLineParser> parsers)
    {
        ArgumentException.ThrowIfNullOrEmpty(outputDateFormat);
        ArgumentNullException.ThrowIfNull(parsers);

        _outputDateFormat = outputDateFormat;
        _parsers = parsers;
    }

    /// <summary>
    /// Tries to convert a single line to its standardized form.
    /// Returns <c>false</c> for blank lines and lines that match no parser.
    /// </summary>
    public bool TryStandardizeLine(string line, out string standardized)
    {
        standardized = string.Empty;
        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        foreach (var parser in _parsers)
        {
            if (parser.TryParse(line, out var record))
            {
                standardized = record.ToTsv(_outputDateFormat);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Processes a sequence of raw lines, yielding the standardized lines and
    /// collecting the unparseable ones into <see cref="LogProcessingResult.Problems"/>.
    /// Blank lines are skipped silently.
    /// </summary>
    public LogProcessingResult Process(IEnumerable<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        var standardized = new List<string>();
        var problems = new List<string>();
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (TryStandardizeLine(line, out var result))
            {
                standardized.Add(result);
            }
            else
            {
                problems.Add(line);
            }
        }

        return new LogProcessingResult(standardized, problems);
    }

    /// <summary>
    /// File-to-file processing. Reads <paramref name="inputPath"/>, writes the
    /// standardized lines to <paramref name="outputPath"/> and any invalid lines
    /// (verbatim) to <paramref name="problemsPath"/>. The problems file is created
    /// only when at least one invalid line is found.
    /// </summary>
    public LogProcessingResult ProcessFile(string inputPath, string outputPath, string problemsPath)
    {
        ArgumentException.ThrowIfNullOrEmpty(inputPath);
        ArgumentException.ThrowIfNullOrEmpty(outputPath);
        ArgumentException.ThrowIfNullOrEmpty(problemsPath);

        if (!File.Exists(inputPath))
        {
            throw new FileNotFoundException("Input log file was not found.", inputPath);
        }

        var result = Process(File.ReadLines(inputPath));

        File.WriteAllLines(outputPath, result.Standardized);
        if (result.Problems.Count > 0)
        {
            File.WriteAllLines(problemsPath, result.Problems);
        }

        return result;
    }
}

/// <summary>Outcome of a standardization run.</summary>
/// <param name="Standardized">Successfully converted, tab-separated lines.</param>
/// <param name="Problems">Lines that could not be parsed, kept in their original form.</param>
public sealed record LogProcessingResult(IReadOnlyList<string> Standardized, IReadOnlyList<string> Problems);
