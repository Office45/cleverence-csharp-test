using Cleverence.TestTask.Core.Logs;
using Xunit;

namespace Cleverence.TestTask.Tests;

public class LogStandardizerTests
{
    private readonly LogStandardizer _sut = new();

    [Fact]
    public void Format1_NoMethod_BecomesDefault()
    {
        const string line = "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";

        Assert.True(_sut.TryStandardizeLine(line, out var result));
        Assert.Equal(
            "2025-03-10\t15:14:49.523\tINFO\tDEFAULT\tВерсия программы: '3.4.0.48729'",
            result);
    }

    [Fact]
    public void Format2_WithMethod_IsPreserved()
    {
        const string line =
            "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";

        Assert.True(_sut.TryStandardizeLine(line, out var result));
        Assert.Equal(
            "2025-03-10\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
            result);
    }

    [Theory]
    [InlineData("INFORMATION", "INFO")]
    [InlineData("WARNING", "WARN")]
    [InlineData("ERROR", "ERROR")]
    [InlineData("DEBUG", "DEBUG")]
    public void Format1_LevelIsNormalized(string rawLevel, string expectedLevel)
    {
        var line = $"01.02.2025 00:00:00.000 {rawLevel} msg";

        Assert.True(_sut.TryStandardizeLine(line, out var result));
        Assert.Equal($"2025-02-01\t00:00:00.000\t{expectedLevel}\tDEFAULT\tmsg", result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("this is not a log line")]
    [InlineData("99.99.9999 15:14:49.523 INFO bad date")] // invalid calendar date
    [InlineData("10.03.2025 15:14:49.523 TRACE unknown level")] // unsupported level
    public void InvalidLines_AreNotStandardized(string line)
    {
        Assert.False(_sut.TryStandardizeLine(line, out _));
    }

    [Fact]
    public void Process_SplitsValidAndProblemLines()
    {
        var lines = new[]
        {
            "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'",
            "garbage line that matches nothing",
            "2025-03-10 15:14:51.5882| WARN|7|Svc.Do| something happened",
            "", // skipped silently
        };

        var result = _sut.Process(lines);

        Assert.Equal(2, result.Standardized.Count);
        Assert.Single(result.Problems);
        Assert.Equal("garbage line that matches nothing", result.Problems[0]);
    }

    [Fact]
    public void CustomDateFormat_FollowsTextualRule()
    {
        var sut = new LogStandardizer("dd-MM-yyyy");
        const string line = "10.03.2025 15:14:49.523 INFORMATION msg";

        Assert.True(sut.TryStandardizeLine(line, out var result));
        Assert.StartsWith("10-03-2025\t", result);
    }

    [Fact]
    public void ProcessFile_WritesOutputAndProblems()
    {
        var dir = Directory.CreateTempSubdirectory("logstd-test");
        try
        {
            var input = Path.Combine(dir.FullName, "in.log");
            var output = Path.Combine(dir.FullName, "out.tsv");
            var problems = Path.Combine(dir.FullName, "problems.txt");

            File.WriteAllLines(input, new[]
            {
                "10.03.2025 15:14:49.523 INFORMATION ok",
                "totally invalid",
            });

            var result = _sut.ProcessFile(input, output, problems);

            Assert.Single(result.Standardized);
            Assert.Single(result.Problems);
            Assert.True(File.Exists(output));
            Assert.True(File.Exists(problems));
            Assert.Equal("totally invalid", File.ReadAllLines(problems)[0]);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void ProcessFile_NoProblems_DoesNotCreateProblemsFile()
    {
        var dir = Directory.CreateTempSubdirectory("logstd-test");
        try
        {
            var input = Path.Combine(dir.FullName, "in.log");
            var output = Path.Combine(dir.FullName, "out.tsv");
            var problems = Path.Combine(dir.FullName, "problems.txt");

            File.WriteAllLines(input, new[] { "10.03.2025 15:14:49.523 INFO ok" });

            _sut.ProcessFile(input, output, problems);

            Assert.True(File.Exists(output));
            Assert.False(File.Exists(problems));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }
}
