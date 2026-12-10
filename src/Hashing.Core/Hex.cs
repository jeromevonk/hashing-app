namespace Hashing.Core;

/// <summary>Converts between bytes and hexadecimal text.</summary>
public static class Hex
{
    /// <summary>Formats bytes as hex. Version 1.5 showed hashes in upper case, so that is the default.</summary>
    public static string Format(ReadOnlySpan<byte> bytes, bool upperCase = true) =>
        upperCase ? Convert.ToHexString(bytes) : Convert.ToHexStringLower(bytes);

    /// <summary>
    /// Parses hex text, ignoring any whitespace (spaces, tabs, line breaks) and letter case.
    /// Fails on any other character and on an odd number of hex digits.
    /// </summary>
    public static bool TryParse(string? text, out byte[] bytes)
    {
        bytes = [];
        if (text is null)
        {
            return false;
        }

        var digits = RemoveWhitespace(text);
        if (digits.Length % 2 != 0)
        {
            return false;
        }

        foreach (var c in digits)
        {
            if (!char.IsAsciiHexDigit(c))
            {
                return false;
            }
        }

        bytes = Convert.FromHexString(digits);
        return true;
    }

    /// <summary>Removes every whitespace character.</summary>
    public static string RemoveWhitespace(string text)
    {
        if (!text.Any(char.IsWhiteSpace))
        {
            return text;
        }

        return string.Concat(text.Where(c => !char.IsWhiteSpace(c)));
    }

    /// <summary>Groups hex digits in pairs separated by spaces ("AABBCC" becomes "AA BB CC").</summary>
    public static string GroupBytes(string hexDigits)
    {
        var digits = RemoveWhitespace(hexDigits);
        var builder = new System.Text.StringBuilder(digits.Length + (digits.Length / 2));
        for (var i = 0; i < digits.Length; i++)
        {
            if (i > 0 && i % 2 == 0)
            {
                builder.Append(' ');
            }

            builder.Append(digits[i]);
        }

        return builder.ToString();
    }
}
