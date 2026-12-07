using System.Buffers;
using System.Diagnostics;

namespace Hashing.Core;

/// <summary>How far a hash computation has got.</summary>
/// <param name="BytesProcessed">Bytes read so far.</param>
/// <param name="TotalBytes">Total size, or null when unknown (for example, standard input).</param>
public readonly record struct HashProgress(long BytesProcessed, long? TotalBytes)
{
    /// <summary>Percentage from 0 to 100, or null when the total size is unknown.</summary>
    public int? Percent => TotalBytes switch
    {
        null => null,
        0 => 100,
        var total => (int)Math.Min(100, BytesProcessed * 100 / total.Value),
    };
}

/// <summary>Computes hashes of byte arrays, streams and files.</summary>
public static class Hasher
{
    /// <summary>Read size. Larger than the 128 KB of version 1.5, which helps on fast disks.</summary>
    public const int BufferSize = 1024 * 1024;

    /// <summary>Minimum time between two progress reports, so a fast disk does not flood the UI.</summary>
    private static readonly TimeSpan ProgressInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>Hashes bytes that are already in memory.</summary>
    public static byte[] Hash(HashAlgorithmKind algorithm, ReadOnlySpan<byte> data)
    {
        using var hasher = IncrementalHasher.Create(algorithm);
        hasher.Append(data);
        return hasher.GetHashAndReset();
    }

    /// <summary>
    /// Reads the stream once and computes every requested hash in that single pass.
    /// </summary>
    public static async Task<IReadOnlyDictionary<HashAlgorithmKind, byte[]>> HashStreamAsync(
        Stream stream,
        IReadOnlyCollection<HashAlgorithmKind> algorithms,
        IProgress<HashProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(algorithms);
        if (algorithms.Count == 0)
        {
            throw new ArgumentException("At least one algorithm is required.", nameof(algorithms));
        }

        long? total = stream.CanSeek ? stream.Length - stream.Position : null;
        // Slowest first: SHA-224 (BouncyCastle, no hardware acceleration), then the 64-bit SHA-2 variants.
        var hashers = algorithms.Distinct()
            .OrderByDescending(a => a switch
            {
                HashAlgorithmKind.Sha224 => 3,
                HashAlgorithmKind.Sha384 or HashAlgorithmKind.Sha512 => 2,
                HashAlgorithmKind.Md5 => 1,
                _ => 0,
            })
            .Select(IncrementalHasher.Create)
            .ToList();
        var buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
        try
        {
            long processed = 0;
            var sinceReport = Stopwatch.StartNew();
            progress?.Report(new HashProgress(0, total));

            int read;
            while ((read = await stream.ReadAsync(buffer.AsMemory(0, BufferSize), cancellationToken).ConfigureAwait(false)) > 0)
            {
                if (hashers.Count == 1)
                {
                    hashers[0].Append(buffer.AsSpan(0, read));
                }
                else
                {
                    // Each algorithm runs on its own core, so hashing with several costs about as much as the slowest one.
                    // The slowest hasher (first in the list) runs on this thread while the others run on the thread pool.
                    // PreferFairness puts them on the global queue, where idle threads pick them up at once; otherwise
                    // they would wait in this thread's local queue and run one after the other.
                    var count = read;
                    var others = new Task[hashers.Count - 1];
                    for (var i = 1; i < hashers.Count; i++)
                    {
                        var hasher = hashers[i];
                        others[i - 1] = Task.Factory.StartNew(
                            () => hasher.Append(buffer.AsSpan(0, count)),
                            cancellationToken,
                            TaskCreationOptions.PreferFairness,
                            TaskScheduler.Default);
                    }

                    hashers[0].Append(buffer.AsSpan(0, count));
                    await Task.WhenAll(others).ConfigureAwait(false);
                }

                processed += read;
                if (progress is not null && sinceReport.Elapsed >= ProgressInterval)
                {
                    progress.Report(new HashProgress(processed, total));
                    sinceReport.Restart();
                }
            }

            progress?.Report(new HashProgress(processed, total ?? processed));
            return hashers.ToDictionary(h => h.Algorithm, h => h.GetHashAndReset());
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
            foreach (var hasher in hashers)
            {
                hasher.Dispose();
            }
        }
    }

    /// <summary>Computes one hash of a stream.</summary>
    public static async Task<byte[]> HashStreamAsync(
        Stream stream,
        HashAlgorithmKind algorithm,
        IProgress<HashProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var results = await HashStreamAsync(stream, [algorithm], progress, cancellationToken).ConfigureAwait(false);
        return results[algorithm];
    }

    /// <summary>Reads the file once and computes every requested hash.</summary>
    public static async Task<IReadOnlyDictionary<HashAlgorithmKind, byte[]>> HashFileAsync(
        string path,
        IReadOnlyCollection<HashAlgorithmKind> algorithms,
        IProgress<HashProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        await using var stream = OpenForHashing(path);
        return await HashStreamAsync(stream, algorithms, progress, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Computes one hash of a file.</summary>
    public static async Task<byte[]> HashFileAsync(
        string path,
        HashAlgorithmKind algorithm,
        IProgress<HashProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var results = await HashFileAsync(path, [algorithm], progress, cancellationToken).ConfigureAwait(false);
        return results[algorithm];
    }

    /// <summary>
    /// Opens a file for reading. FileShare.ReadWrite lets us hash files other programs have open,
    /// such as logs that are still being written.
    /// </summary>
    public static FileStream OpenForHashing(string path) => new(
        path,
        new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.ReadWrite | FileShare.Delete,
            Options = FileOptions.Asynchronous | FileOptions.SequentialScan,
            BufferSize = 0, // we already read in large blocks
        });
}
