namespace Hashing.Core;

/// <summary>The hash algorithms the app supports.</summary>
public enum HashAlgorithmKind
{
    Md5,
    Sha1,
    Sha224,
    Sha256,
    Sha384,
    Sha512,
}

/// <summary>Names, sizes and parsing for <see cref="HashAlgorithmKind"/>.</summary>
public static class HashAlgorithms
{
    /// <summary>All algorithms, in the order the app shows them.</summary>
    public static IReadOnlyList<HashAlgorithmKind> All { get; } =
    [
        HashAlgorithmKind.Md5,
        HashAlgorithmKind.Sha1,
        HashAlgorithmKind.Sha224,
        HashAlgorithmKind.Sha256,
        HashAlgorithmKind.Sha384,
        HashAlgorithmKind.Sha512,
    ];

    /// <summary>Display name, e.g. "SHA-256".</summary>
    public static string DisplayName(this HashAlgorithmKind kind) => kind switch
    {
        HashAlgorithmKind.Md5 => "MD5",
        HashAlgorithmKind.Sha1 => "SHA-1",
        HashAlgorithmKind.Sha224 => "SHA-224",
        HashAlgorithmKind.Sha256 => "SHA-256",
        HashAlgorithmKind.Sha384 => "SHA-384",
        HashAlgorithmKind.Sha512 => "SHA-512",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    /// <summary>Name used by BSD-style checksum lines ("SHA256 (file) = ..."), e.g. "SHA256".</summary>
    public static string TagName(this HashAlgorithmKind kind) => kind.DisplayName().Replace("-", "", StringComparison.Ordinal);

    /// <summary>Command-line name, e.g. "sha256".</summary>
    public static string CliName(this HashAlgorithmKind kind) => kind.TagName().ToLowerInvariant();

    /// <summary>Digest size in bytes.</summary>
    public static int DigestSize(this HashAlgorithmKind kind) => kind switch
    {
        HashAlgorithmKind.Md5 => 16,
        HashAlgorithmKind.Sha1 => 20,
        HashAlgorithmKind.Sha224 => 28,
        HashAlgorithmKind.Sha256 => 32,
        HashAlgorithmKind.Sha384 => 48,
        HashAlgorithmKind.Sha512 => 64,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    /// <summary>
    /// Parses names such as "sha256", "SHA-256", "Sha256" or "md5". Case, dashes and underscores are ignored.
    /// </summary>
    public static bool TryParse(string? text, out HashAlgorithmKind kind)
    {
        kind = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var normalized = text.Trim().Replace("-", "", StringComparison.Ordinal).Replace("_", "", StringComparison.Ordinal);
        foreach (var candidate in All)
        {
            if (string.Equals(candidate.TagName(), normalized, StringComparison.OrdinalIgnoreCase))
            {
                kind = candidate;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Finds the algorithm whose digest has this many bytes. Every supported algorithm has a different size,
    /// so the answer is never ambiguous.
    /// </summary>
    public static bool TryFromDigestSize(int bytes, out HashAlgorithmKind kind)
    {
        foreach (var candidate in All)
        {
            if (candidate.DigestSize() == bytes)
            {
                kind = candidate;
                return true;
            }
        }

        kind = default;
        return false;
    }
}
