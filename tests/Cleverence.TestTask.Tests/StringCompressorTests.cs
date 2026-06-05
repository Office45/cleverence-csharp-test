using Cleverence.TestTask.Core;
using Xunit;

namespace Cleverence.TestTask.Tests;

public class StringCompressorTests
{
    [Theory]
    [InlineData("aaabbcccdde", "a3b2c3d2e")] // example from the task
    [InlineData("", "")]
    [InlineData("a", "a")]
    [InlineData("ab", "ab")]
    [InlineData("aabbcc", "a2b2c2")]
    [InlineData("aaaaaaaaaa", "a10")] // multi-digit run length
    [InlineData("abc", "abc")]
    public void Compress_ProducesExpectedEncoding(string input, string expected)
    {
        Assert.Equal(expected, StringCompressor.Compress(input));
    }

    [Theory]
    [InlineData("a3b2c3d2e", "aaabbcccdde")]
    [InlineData("", "")]
    [InlineData("a", "a")]
    [InlineData("a10", "aaaaaaaaaa")]
    [InlineData("abc", "abc")]
    public void Decompress_RestoresOriginal(string compressed, string expected)
    {
        Assert.Equal(expected, StringCompressor.Decompress(compressed));
    }

    [Theory]
    [InlineData("aaabbcccdde")]
    [InlineData("abcdefghijklmnopqrstuvwxyz")]
    [InlineData("zzzzzzzzzzzzzaaab")]
    [InlineData("")]
    public void Compress_Then_Decompress_RoundTrips(string original)
    {
        var roundTripped = StringCompressor.Decompress(StringCompressor.Compress(original));
        Assert.Equal(original, roundTripped);
    }

    [Theory]
    [InlineData("Hello")]   // uppercase
    [InlineData("ab1")]     // digit
    [InlineData("a b")]     // space
    public void Compress_RejectsNonLowercaseLatin(string input)
    {
        Assert.Throws<ArgumentException>(() => StringCompressor.Compress(input));
    }

    [Theory]
    [InlineData("3ab")]  // starts with a digit
    [InlineData("a0")]   // zero run length is never emitted by Compress
    [InlineData("a1")]   // a count of 1 is never emitted by Compress
    public void Decompress_RejectsMalformedInput(string compressed)
    {
        Assert.Throws<FormatException>(() => StringCompressor.Decompress(compressed));
    }

    [Fact]
    public void Compress_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => StringCompressor.Compress(null!));
    }
}
