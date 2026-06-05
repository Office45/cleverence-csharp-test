using Cleverence.TestTask.Core.Logs;

// Console entry point for Задача 3 (log standardization).
//
// Usage:
//   logstd <input> [output] [problems] [--date-format <fmt>]
//
//   input          path to the raw log file (required)
//   output         path for standardized TSV output  (default: <input>.standardized.tsv)
//   problems       path for invalid lines            (default: problems.txt next to the output)
//   --date-format  .NET date format for the Date column (default: yyyy-MM-dd, matching the task examples)

return Cli.Run(args);

internal static class Cli
{
    public static int Run(string[] args)
    {
        if (args.Length == 0 || args[0] is "-h" or "--help")
        {
            PrintUsage();
            return args.Length == 0 ? 1 : 0;
        }

        string? input = null;
        string? output = null;
        string? problems = null;
        var dateFormat = LogStandardizer.DefaultOutputDateFormat;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg is "--date-format")
            {
                if (i + 1 >= args.Length)
                {
                    Console.Error.WriteLine("Error: --date-format requires a value.");
                    return 2;
                }

                dateFormat = args[++i];
            }
            else if (input is null)
            {
                input = arg;
            }
            else if (output is null)
            {
                output = arg;
            }
            else if (problems is null)
            {
                problems = arg;
            }
            else
            {
                Console.Error.WriteLine($"Error: unexpected argument '{arg}'.");
                return 2;
            }
        }

        if (input is null)
        {
            Console.Error.WriteLine("Error: input file is required.");
            PrintUsage();
            return 2;
        }

        output ??= Path.ChangeExtension(input, ".standardized.tsv");
        problems ??= Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output)) ?? ".", "problems.txt");

        try
        {
            var standardizer = new LogStandardizer(dateFormat);
            var result = standardizer.ProcessFile(input, output, problems);

            Console.WriteLine($"Standardized {result.Standardized.Count} line(s) -> {output}");
            if (result.Problems.Count > 0)
            {
                Console.WriteLine($"Found {result.Problems.Count} invalid line(s)  -> {problems}");
            }
            else
            {
                Console.WriteLine("No invalid lines.");
            }

            return 0;
        }
        catch (FileNotFoundException ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message} ({ex.FileName})");
            return 3;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
            return 4;
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine(
            """
            Log standardizer (Задача 3)

            Usage:
              logstd <input> [output] [problems] [--date-format <fmt>]

              input          path to the raw log file (required)
              output         standardized TSV output (default: <input>.standardized.tsv)
              problems       invalid lines, original form (default: problems.txt next to output)
              --date-format  date format for the Date column (default: yyyy-MM-dd)
            """);
    }
}
