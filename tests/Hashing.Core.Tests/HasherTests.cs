using System.Text;
using Hashing.Core;

namespace Hashing.Core.Tests;

public class HasherTests
{
    // Test vectors from NIST FIPS 180 examples and RFC 1321 (MD5).
    public static TheoryData<HashAlgorithmKind, string, string> KnownAnswers => new()
    {
        { HashAlgorithmKind.Md5, "", "d41d8cd98f00b204e9800998ecf8427e" },
        { HashAlgorithmKind.Md5, "abc", "900150983cd24fb0d6963f7d28e17f72" },
        { HashAlgorithmKind.Sha1, "", "da39a3ee5e6b4b0d3255bfef95601890afd80709" },
        { HashAlgorithmKind.Sha1, "abc", "a9993e364706816aba3e25717850c26c9cd0d89d" },
        { HashAlgorithmKind.Sha224, "", "d14a028c2a3a2bc9476102bb288234c415a2b01f828ea62ac5b3e42f" },
        { HashAlgorithmKind.Sha224, "abc", "23097d223405d8228642a477bda255b32aadbce4bda0b3f7e36c9da7" },
        { HashAlgorithmKind.Sha256, "", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855" },
        { HashAlgorithmKind.Sha256, "abc", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad" },
        { HashAlgorithmKind.Sha384, "", "38b060a751ac96384cd9327eb1b1e36a21fdb71114be07434c0cc7bf63f6e1da274edebfe76f65fbd51ad2f14898b95b" },
        { HashAlgorithmKind.Sha384, "abc", "cb00753f45a35e8bb5a03d699ac65007272c32ab0eded1631a8b605a43ff5bed8086072ba1e7cc2358baeca134c825a7" },
        { HashAlgorithmKind.Sha512, "", "cf83e1357eefb8bdf1542850d66d8007d620e4050b5715dc83f4a921d36ce9ce47d0d13c5d85f2b0ff8318d2877eec2f63b931bd47417a81a538327af927da3e" },
        { HashAlgorithmKind.Sha512, "abc", "ddaf35a193617abacc417349ae20413112e6fa4e89a97ea20a9eeee64b55d39a2192992a274fc1a836ba3c23a3feebbd454d4423643ce80e2a9ac94fa54ca49f" },
    };

    // One million times the letter 'a' (NIST long-message vectors). Longer than the read buffer,
    // so this also exercises hashing in several blocks.
    public static TheoryData<HashAlgorithmKind, string> MillionA => new()
    {
        { HashAlgorithmKind.Md5, "7707d6ae4e027c70eea2a935c2296f21" },
        { HashAlgorithmKind.Sha1, "34aa973cd4c4daa4f61eeb2bdbad27316534016f" },
        { HashAlgorithmKind.Sha224, "20794655980c91d8bbb4c1ea97618a4bf03f42581948b2ee4ee7ad67" },
        { HashAlgorithmKind.Sha256, "cdc76e5c9914fb9281a1c7e284d73e67f1809a48a497200e046d39ccc7112cd0" },
        { HashAlgorithmKind.Sha384, "9d0e1809716474cb086e834e310a4a1ced149e9c00f248527972cec5704c2a5b07b8b3dc38ecc4ebae97ddd87f3d8985" },
        { HashAlgorithmKind.Sha512, "e718483d0ce769644e2e42c7bc15b4638e1f98b13b2044285632a803afa973ebde0ff244877ea60a4cb0432ce577c31beb009c5c2c49aa2e4eadb217ad8cc09b" },
    };

    [Theory]
    [MemberData(nameof(KnownAnswers))]
    public void Hash_of_bytes_matches_known_answer(HashAlgorithmKind algorithm, string input, string expected)
    {
        var hash = Hasher.Hash(algorithm, Encoding.ASCII.GetBytes(input));

        Assert.Equal(expected, Hex.Format(hash, upperCase: false));
        Assert.Equal(algorithm.DigestSize(), hash.Length);
    }

    [Theory]
    [MemberData(nameof(KnownAnswers))]
    public async Task Hash_of_stream_matches_known_answer(HashAlgorithmKind algorithm, string input, string expected)
    {
        using var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));

        var hash = await Hasher.HashStreamAsync(stream, algorithm);

        Assert.Equal(expected, Hex.Format(hash, upperCase: false));
    }

    [Theory]
    [MemberData(nameof(MillionA))]
    public async Task Hash_of_one_million_a_matches_known_answer(HashAlgorithmKind algorithm, string expected)
    {
        using var stream = new MemoryStream(Enumerable.Repeat((byte)'a', 1_000_000).ToArray());

        var hash = await Hasher.HashStreamAsync(stream, algorithm);

        Assert.Equal(expected, Hex.Format(hash, upperCase: false));
    }

    [Fact]
    public async Task All_algorithms_in_one_pass_match_separate_runs()
    {
        // 3.5 buffers of pseudo-random data, so the last read is partial.
        var data = new byte[(Hasher.BufferSize * 7) / 2];
        new Random(42).NextBytes(data);
        using var stream = new MemoryStream(data);

        var together = await Hasher.HashStreamAsync(stream, HashAlgorithms.All);

        Assert.Equal(HashAlgorithms.All.Count, together.Count);
        foreach (var algorithm in HashAlgorithms.All)
        {
            Assert.Equal(Hasher.Hash(algorithm, data), together[algorithm]);
        }
    }

    [Fact]
    public async Task Hashing_a_file_gives_same_result_as_hashing_its_bytes()
    {
        var path = Path.GetTempFileName();
        try
        {
            var data = new byte[123_457];
            new Random(7).NextBytes(data);
            await File.WriteAllBytesAsync(path, data);

            var hash = await Hasher.HashFileAsync(path, HashAlgorithmKind.Sha256);

            Assert.Equal(Hasher.Hash(HashAlgorithmKind.Sha256, data), hash);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task File_open_for_writing_by_another_program_can_still_be_hashed()
    {
        var path = Path.GetTempFileName();
        try
        {
            await using var writer = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            await writer.WriteAsync("abc"u8.ToArray());
            await writer.FlushAsync();

            var hash = await Hasher.HashFileAsync(path, HashAlgorithmKind.Md5);

            Assert.Equal("900150983CD24FB0D6963F7D28E17F72", Hex.Format(hash));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task Cancellation_stops_hashing()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        using var stream = new MemoryStream(new byte[Hasher.BufferSize * 2]);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => Hasher.HashStreamAsync(stream, HashAlgorithmKind.Sha256, cancellationToken: cts.Token));
    }

    [Fact]
    public async Task Progress_ends_at_100_percent()
    {
        var reports = new List<HashProgress>();
        var progress = new SynchronousProgress<HashProgress>(reports.Add);
        using var stream = new MemoryStream(new byte[Hasher.BufferSize * 3]);

        await Hasher.HashStreamAsync(stream, HashAlgorithmKind.Md5, progress);

        Assert.Equal(0, reports[0].Percent);
        Assert.Equal(100, reports[^1].Percent);
        Assert.Equal(stream.Length, reports[^1].BytesProcessed);
    }

    [Fact]
    public async Task Empty_file_reports_100_percent()
    {
        var reports = new List<HashProgress>();
        using var stream = new MemoryStream();

        await Hasher.HashStreamAsync(stream, HashAlgorithmKind.Md5, new SynchronousProgress<HashProgress>(reports.Add));

        Assert.Equal(100, reports[^1].Percent);
    }

    [Fact]
    public async Task Missing_file_throws_FileNotFoundException()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        await Assert.ThrowsAsync<FileNotFoundException>(
            () => Hasher.HashFileAsync(path, HashAlgorithmKind.Md5));
    }

    [Fact]
    public async Task File_names_with_accents_and_non_latin_characters_work()
    {
        // Version 1.5 opened files through the ANSI code page, so names like these could fail with error 123.
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "ação_文件_файл.txt");
            await File.WriteAllTextAsync(path, "abc");

            var hash = await Hasher.HashFileAsync(path, HashAlgorithmKind.Sha1);

            Assert.Equal("A9993E364706816ABA3E25717850C26C9CD0D89D", Hex.Format(hash));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    /// <summary>Progress&lt;T&gt; posts to the thread pool; tests need reports delivered in order.</summary>
    private sealed class SynchronousProgress<T>(Action<T> handler) : IProgress<T>
    {
        public void Report(T value) => handler(value);
    }
}
