namespace Hashing.Core;

/// <summary>Compares a hash someone typed or pasted with computed hashes.</summary>
public static class HashVerifier
{
    /// <summary>
    /// Turns a typed or pasted hash into upper-case hex without whitespace.
    /// Fails if anything other than hex digits and whitespace is present, or if the digit count is odd.
    /// </summary>
    public static bool TryNormalize(string? text, out string normalized)
    {
        normalized = string.Empty;
        if (!Hex.TryParse(text, out var bytes) || bytes.Length == 0)
        {
            return false;
        }

        normalized = Hex.Format(bytes);
        return true;
    }

    /// <summary>Guesses the algorithm from the length of a hash, e.g. 64 hex digits means SHA-256.</summary>
    public static bool TryIdentifyAlgorithm(string? text, out HashAlgorithmKind algorithm)
    {
        algorithm = default;
        return Hex.TryParse(text, out var bytes) && HashAlgorithms.TryFromDigestSize(bytes.Length, out algorithm);
    }

    /// <summary>True when the text (any case, any whitespace) is the same hash as <paramref name="actual"/>.</summary>
    public static bool Matches(string? expected, ReadOnlySpan<byte> actual) =>
        Hex.TryParse(expected, out var bytes) && bytes.AsSpan().SequenceEqual(actual);

    /// <summary>Returns which of the computed hashes the text matches, if any.</summary>
    public static HashAlgorithmKind? FindMatch(string? expected, IReadOnlyDictionary<HashAlgorithmKind, byte[]> computed)
    {
        ArgumentNullException.ThrowIfNull(computed);
        foreach (var algorithm in HashAlgorithms.All)
        {
            if (computed.TryGetValue(algorithm, out var hash) && Matches(expected, hash))
            {
                return algorithm;
            }
        }

        return null;
    }
}
