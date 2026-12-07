using System.Text;

namespace Hashing.Core;

/// <summary>
/// One line of a checksum file, in the formats of the GNU coreutils tools (sha256sum, md5sum...):
/// <list type="bullet">
/// <item>GNU: <c>e3b0c442...  file.txt</c> (two spaces, or a space and <c>*</c> for binary mode)</item>
/// <item>BSD / <c>--tag</c>: <c>SHA256 (file.txt) = e3b0c442...</c></item>
/// </list>
/// File names containing a backslash or a line break are escaped as coreutils does: the line starts with a
/// backslash and the name uses <c>\\</c> and <c>\n</c>.
/// </summary>
public sealed record ChecksumLine(HashAlgorithmKind Algorithm, string Hash, string FileName)
{
    /// <summary>GNU format: <c>hash  file</c>.</summary>
    public string ToGnuFormat(bool upperCase = false)
    {
        var (name, escaped) = Escape(FileName);
        var hash = upperCase ? Hash.ToUpperInvariant() : Hash.ToLowerInvariant();
        return (escaped ? "\\" : "") + hash + "  " + name;
    }

    /// <summary>BSD format: <c>SHA256 (file) = hash</c>.</summary>
    public string ToBsdFormat(bool upperCase = false)
    {
        var (name, escaped) = Escape(FileName);
        var hash = upperCase ? Hash.ToUpperInvariant() : Hash.ToLowerInvariant();
        return (escaped ? "\\" : "") + Algorithm.TagName() + " (" + name + ") = " + hash;
    }

    /// <summary>
    /// Parses a GNU or BSD line. For GNU lines, which do not name the algorithm, it is taken from
    /// <paramref name="expectedAlgorithm"/> or, if that is null, guessed from the hash length.
    /// </summary>
    public static bool TryParse(string? line, HashAlgorithmKind? expectedAlgorithm, out ChecksumLine? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        line = line.TrimEnd('\r', '\n');
        var escaped = line.StartsWith('\\');
        if (escaped)
        {
            line = line[1..];
        }

        return TryParseBsd(line, escaped, out result) || TryParseGnu(line, escaped, expectedAlgorithm, out result);
    }

    private static bool TryParseBsd(string line, bool escaped, out ChecksumLine? result)
    {
        result = null;
        var open = line.IndexOf(" (", StringComparison.Ordinal);
        var close = line.LastIndexOf(") = ", StringComparison.Ordinal);
        if (open <= 0 || close < open)
        {
            return false;
        }

        if (!HashAlgorithms.TryParse(line[..open], out var algorithm))
        {
            return false;
        }

        var hash = line[(close + 4)..].Trim();
        if (!IsHashFor(hash, algorithm))
        {
            return false;
        }

        var name = line[(open + 2)..close];
        result = new ChecksumLine(algorithm, hash.ToUpperInvariant(), escaped ? Unescape(name) : name);
        return true;
    }

    private static bool TryParseGnu(string line, bool escaped, HashAlgorithmKind? expectedAlgorithm, out ChecksumLine? result)
    {
        result = null;
        var space = line.IndexOf(' ', StringComparison.Ordinal);
        if (space <= 0 || space + 2 > line.Length)
        {
            return false;
        }

        // After the hash comes one space and then a mode character: ' ' (text) or '*' (binary).
        var mode = line[space + 1];
        if (mode is not (' ' or '*'))
        {
            return false;
        }

        var hash = line[..space];
        HashAlgorithmKind algorithm;
        if (expectedAlgorithm is { } expected)
        {
            algorithm = expected;
        }
        else if (!HashVerifier.TryIdentifyAlgorithm(hash, out algorithm))
        {
            return false;
        }

        if (!IsHashFor(hash, algorithm))
        {
            return false;
        }

        var name = line[(space + 2)..];
        if (name.Length == 0)
        {
            return false;
        }

        result = new ChecksumLine(algorithm, hash.ToUpperInvariant(), escaped ? Unescape(name) : name);
        return true;
    }

    private static bool IsHashFor(string hash, HashAlgorithmKind algorithm) =>
        hash.Length == algorithm.DigestSize() * 2 && hash.All(char.IsAsciiHexDigit);

    private static (string Name, bool Escaped) Escape(string name)
    {
        if (name.IndexOfAny(['\\', '\n', '\r']) < 0)
        {
            return (name, false);
        }

        var builder = new StringBuilder(name.Length + 8);
        foreach (var c in name)
        {
            builder.Append(c switch
            {
                '\\' => "\\\\",
                '\n' => "\\n",
                '\r' => "\\r",
                _ => c.ToString(),
            });
        }

        return (builder.ToString(), true);
    }

    private static string Unescape(string name)
    {
        var builder = new StringBuilder(name.Length);
        for (var i = 0; i < name.Length; i++)
        {
            if (name[i] == '\\' && i + 1 < name.Length)
            {
                i++;
                builder.Append(name[i] switch
                {
                    'n' => '\n',
                    'r' => '\r',
                    _ => name[i],
                });
            }
            else
            {
                builder.Append(name[i]);
            }
        }

        return builder.ToString();
    }
}
