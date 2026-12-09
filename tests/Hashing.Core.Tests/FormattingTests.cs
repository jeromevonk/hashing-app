using System.Globalization;
using Hashing.Core;

namespace Hashing.Core.Tests;

public class HashAlgorithmsTests
{
    [Theory]
    [InlineData("md5", HashAlgorithmKind.Md5)]
    [InlineData("SHA-1", HashAlgorithmKind.Sha1)]
    [InlineData("sha1", HashAlgorithmKind.Sha1)]
    [InlineData("Sha_512", HashAlgorithmKind.Sha512)]
    [InlineData(" SHA256 ", HashAlgorithmKind.Sha256)]
    [InlineData("sha-384", HashAlgorithmKind.Sha384)]
    [InlineData("SHA512", HashAlgorithmKind.Sha512)]
    public void TryParse_accepts_common_spellings(string text, HashAlgorithmKind expected)
    {
        Assert.True(HashAlgorithms.TryParse(text, out var kind));
        Assert.Equal(expected, kind);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("sha3")]
    [InlineData("sha224")] // removed in 2.0: .NET does not provide it
    [InlineData("crc32")]
    public void TryParse_rejects_unknown_names(string? text) => Assert.False(HashAlgorithms.TryParse(text, out _));

    [Fact]
    public void Every_algorithm_has_a_distinct_digest_size()
    {
        var sizes = HashAlgorithms.All.Select(a => a.DigestSize()).ToList();
        Assert.Equal(sizes.Count, sizes.Distinct().Count());
        foreach (var algorithm in HashAlgorithms.All)
        {
            Assert.True(HashAlgorithms.TryFromDigestSize(algorithm.DigestSize(), out var found));
            Assert.Equal(algorithm, found);
        }
    }

    [Fact]
    public void Names_follow_the_expected_conventions()
    {
        Assert.Equal("SHA-256", HashAlgorithmKind.Sha256.DisplayName());
        Assert.Equal("SHA256", HashAlgorithmKind.Sha256.TagName());
        Assert.Equal("sha256", HashAlgorithmKind.Sha256.CliName());
        Assert.Equal("MD5", HashAlgorithmKind.Md5.TagName());
    }
}

public class HexTests
{
    [Fact]
    public void Format_is_upper_case_by_default() => Assert.Equal("0AFF", Hex.Format([0x0a, 0xff]));

    [Fact]
    public void Format_can_be_lower_case() => Assert.Equal("0aff", Hex.Format([0x0a, 0xff], upperCase: false));

    [Theory]
    [InlineData("0aff", new byte[] { 0x0a, 0xff })]
    [InlineData("0A FF", new byte[] { 0x0a, 0xff })]
    [InlineData(" 0a\tf f\r\n", new byte[] { 0x0a, 0xff })]
    [InlineData("", new byte[0])]
    public void TryParse_ignores_whitespace_and_case(string text, byte[] expected)
    {
        Assert.True(Hex.TryParse(text, out var bytes));
        Assert.Equal(expected, bytes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("abc")] // odd number of digits: 1.5 silently dropped the last digit
    [InlineData("0g")]
    [InlineData("é1")]
    [InlineData("0x0a")]
    public void TryParse_rejects_invalid_input(string? text) => Assert.False(Hex.TryParse(text, out _));

    [Theory]
    [InlineData("", "")]
    [InlineData("a", "a")]
    [InlineData("aabbc", "aa bb c")]
    [InlineData("aa bbcc", "aa bb cc")]
    public void GroupBytes_puts_a_space_between_bytes(string input, string expected) =>
        Assert.Equal(expected, Hex.GroupBytes(input));
}

public class HashVerifierTests
{
    private static readonly byte[] Md5OfAbc = Convert.FromHexString("900150983cd24fb0d6963f7d28e17f72");
    private static readonly byte[] Sha1OfAbc = Convert.FromHexString("a9993e364706816aba3e25717850c26c9cd0d89d");

    [Theory]
    [InlineData("900150983cd24fb0d6963f7d28e17f72")]
    [InlineData("900150983CD24FB0D6963F7D28E17F72")]
    [InlineData("  90 01 50 98 3c d2 4f b0 d6 96 3f 7d 28 e1 7f 72 \r\n")]
    public void Matches_ignores_case_and_whitespace(string expected) => Assert.True(HashVerifier.Matches(expected, Md5OfAbc));

    [Theory]
    [InlineData("900150983cd24fb0d6963f7d28e17f73")]
    [InlineData("900150983cd24fb0d6963f7d28e17f")]
    [InlineData("not a hash")]
    [InlineData("")]
    public void Matches_rejects_other_text(string expected) => Assert.False(HashVerifier.Matches(expected, Md5OfAbc));

    [Fact]
    public void FindMatch_names_the_matching_algorithm()
    {
        var computed = new Dictionary<HashAlgorithmKind, byte[]>
        {
            [HashAlgorithmKind.Md5] = Md5OfAbc,
            [HashAlgorithmKind.Sha1] = Sha1OfAbc,
        };

        Assert.Equal(HashAlgorithmKind.Sha1, HashVerifier.FindMatch("A9993E364706816ABA3E25717850C26C9CD0D89D", computed));
        Assert.Null(HashVerifier.FindMatch("00", computed));
    }

    [Fact]
    public void TryIdentifyAlgorithm_uses_the_hash_length()
    {
        Assert.True(HashVerifier.TryIdentifyAlgorithm(new string('a', 64), out var algorithm));
        Assert.Equal(HashAlgorithmKind.Sha256, algorithm);
        Assert.False(HashVerifier.TryIdentifyAlgorithm(new string('a', 30), out _));
    }

    [Fact]
    public void TryNormalize_returns_upper_case_without_spaces()
    {
        Assert.True(HashVerifier.TryNormalize("ab cd", out var normalized));
        Assert.Equal("ABCD", normalized);
        Assert.False(HashVerifier.TryNormalize("xyz", out _));
        Assert.False(HashVerifier.TryNormalize("   ", out _));
    }
}

public class ReportsTests
{
    private static readonly string FilePath = Path.Combine(Path.GetTempPath(), "folder", "setup.exe");

    [Fact]
    public void SingleFile_report_has_the_1_5_layout()
    {
        var hashes = new Dictionary<HashAlgorithmKind, string>
        {
            [HashAlgorithmKind.Sha512] = "CC",
            [HashAlgorithmKind.Md5] = "AA",
            [HashAlgorithmKind.Sha256] = "",
        };

        var report = Reports.SingleFile(FilePath, hashes);

        var expected =
            "File    : setup.exe\r\n" +
            "Path    : " + Path.GetDirectoryName(FilePath) + "\r\n" +
            "MD5     : AA\r\n" +
            "SHA-512 : CC\r\n";
        Assert.Equal(expected, report);
    }

    [Fact]
    public void MultipleFiles_report_has_the_1_5_layout()
    {
        var culture = CultureInfo.InvariantCulture;
        var when = new DateTime(2026, 1, 2, 3, 4, 5);
        var entries = new[]
        {
            new FileHashEntry("/x/app.exe", "AAAA", null, 10, when, "1.2.3.4"),
            new FileHashEntry("/x/notes.txt", "BBBB", null, 20, when),
            new FileHashEntry("/x/locked.bin", null, "The file is in use."),
        };

        var report = Reports.MultipleFiles(entries, HashAlgorithmKind.Sha1, "\n", culture);

        var expected =
            "File      : app.exe\n" +
            "Version   : 1.2.3.4\n" +
            "Size      : 10 bytes\n" +
            "Last write: " + when.ToString(culture) + "\n" +
            "SHA1      : AAAA\n" +
            "\n" +
            "File      : notes.txt\n" +
            "Size      : 20 bytes\n" +
            "Last write: " + when.ToString(culture) + "\n" +
            "SHA1      : BBBB\n" +
            "\n" +
            "File      : locked.bin\n" +
            "!Failed!  : The file is in use.";
        Assert.Equal(expected, report);
    }

    [Fact]
    public void Generated_header_is_prepended()
    {
        var when = new DateTime(2026, 1, 2, 3, 4, 5);

        var text = Reports.WithGeneratedHeader("body", when, "\n", CultureInfo.InvariantCulture);

        Assert.Equal("Generated at " + when.ToString(CultureInfo.InvariantCulture) + "\n\nbody\n", text);
    }
}

public class ChecksumLineTests
{
    private const string Sha256OfEmpty = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

    [Fact]
    public void Formats_like_coreutils()
    {
        var line = new ChecksumLine(HashAlgorithmKind.Sha256, Sha256OfEmpty.ToUpperInvariant(), "dir/empty file.txt");

        Assert.Equal(Sha256OfEmpty + "  dir/empty file.txt", line.ToGnuFormat());
        Assert.Equal("SHA256 (dir/empty file.txt) = " + Sha256OfEmpty, line.ToBsdFormat());
    }

    [Theory]
    [InlineData(Sha256OfEmpty + "  empty.txt")]
    [InlineData(Sha256OfEmpty + " *empty.txt")]
    [InlineData("SHA256 (empty.txt) = " + Sha256OfEmpty)]
    [InlineData("SHA256 (empty.txt) = " + Sha256OfEmpty + "\r\n")]
    public void Parses_gnu_and_bsd_lines(string text)
    {
        Assert.True(ChecksumLine.TryParse(text, null, out var line));
        Assert.Equal(HashAlgorithmKind.Sha256, line!.Algorithm);
        Assert.Equal("empty.txt", line.FileName);
        Assert.Equal(Sha256OfEmpty.ToUpperInvariant(), line.Hash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("hello world")]
    [InlineData("abcd  file.txt")] // no algorithm has a 2-byte digest
    [InlineData(Sha256OfEmpty + "  ")]
    [InlineData("SHA256 (x) = abcd")]
    [InlineData("CRC32 (x) = abcd")]
    public void Rejects_malformed_lines(string text) => Assert.False(ChecksumLine.TryParse(text, null, out _));

    [Fact]
    public void Gnu_line_with_wrong_length_for_the_expected_algorithm_is_rejected() =>
        Assert.False(ChecksumLine.TryParse(Sha256OfEmpty + "  x", HashAlgorithmKind.Md5, out _));

    [Fact]
    public void Names_with_backslashes_and_line_breaks_round_trip()
    {
        var original = new ChecksumLine(HashAlgorithmKind.Sha256, Sha256OfEmpty.ToUpperInvariant(), "a\\b\nc");

        foreach (var text in new[] { original.ToGnuFormat(), original.ToBsdFormat() })
        {
            Assert.StartsWith("\\", text, StringComparison.Ordinal);
            Assert.DoesNotContain('\n', text);
            Assert.True(ChecksumLine.TryParse(text, null, out var parsed));
            Assert.Equal(original, parsed);
        }
    }
}
