using System.Text;

namespace Cleverence.TestTask.Core;

/// <summary>
/// Задача 1. Run-length compression / decompression of a string built from
/// lowercase latin letters.
///
/// A run of N identical letters <c>s</c> is encoded as:
///   * <c>s</c>        when N == 1 (the count is omitted),
///   * <c>sN</c>       when N &gt; 1.
///
/// Example: "aaabbcccdde" &lt;-&gt; "a3b2c3d2e".
///
/// The encoding is unambiguous because the alphabet (letters) and the run
/// counters (digits) use disjoint character sets, so multi-digit counters
/// such as "a10" decode correctly.
/// </summary>
public static class StringCompressor
{
    /// <summary>Compresses <paramref name="input"/> using the RLE scheme above.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="input"/> contains a non lowercase-latin character.</exception>
    public static string Compress(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var builder = new StringBuilder(input.Length);
        var index = 0;
        while (index < input.Length)
        {
            var current = input[index];
            if (!IsLowercaseLatin(current))
            {
                throw new ArgumentException(
                    $"Unsupported character '{current}' at position {index}; only 'a'..'z' are allowed.",
                    nameof(input));
            }

            var runLength = 1;
            while (index + runLength < input.Length && input[index + runLength] == current)
            {
                runLength++;
            }

            builder.Append(current);
            if (runLength > 1)
            {
                builder.Append(runLength);
            }

            index += runLength;
        }

        return builder.ToString();
    }

    /// <summary>Restores the original string produced by <see cref="Compress"/>.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="compressed"/> is null.</exception>
    /// <exception cref="FormatException">The input is not a valid compressed string.</exception>
    public static string Decompress(string compressed)
    {
        ArgumentNullException.ThrowIfNull(compressed);

        var builder = new StringBuilder(compressed.Length);
        var index = 0;
        while (index < compressed.Length)
        {
            var letter = compressed[index];
            if (!IsLowercaseLatin(letter))
            {
                throw new FormatException(
                    $"Expected a lowercase latin letter at position {index} but found '{letter}'.");
            }

            index++;

            var digitsStart = index;
            long count = 0;
            while (index < compressed.Length && char.IsAsciiDigit(compressed[index]))
            {
                count = count * 10 + (compressed[index] - '0');
                if (count > int.MaxValue)
                {
                    throw new FormatException($"Run length starting at position {digitsStart} is too large.");
                }

                index++;
            }

            if (index == digitsStart)
            {
                count = 1; // No explicit counter => a single occurrence.
            }
            else if (count < 2)
            {
                // Compress never emits "0" or "1"; such input is malformed.
                throw new FormatException(
                    $"Invalid run length '{count}' at position {digitsStart}; expected a value of 2 or more.");
            }

            builder.Append(letter, (int)count);
        }

        return builder.ToString();
    }

    private static bool IsLowercaseLatin(char c) => c is >= 'a' and <= 'z';
}
