using System.Security.Cryptography;

namespace Hashing.Core;

/// <summary>
/// Computes one hash over data that arrives in pieces, with the operating system's cryptography through .NET
/// (CNG on Windows, OpenSSL on Linux and macOS).
/// </summary>
public abstract class IncrementalHasher : IDisposable
{
    protected IncrementalHasher(HashAlgorithmKind algorithm) => Algorithm = algorithm;

    public HashAlgorithmKind Algorithm { get; }

    public static IncrementalHasher Create(HashAlgorithmKind algorithm) => algorithm switch
    {
        HashAlgorithmKind.Md5 => new DotNetHasher(algorithm, HashAlgorithmName.MD5),
        HashAlgorithmKind.Sha1 => new DotNetHasher(algorithm, HashAlgorithmName.SHA1),
        HashAlgorithmKind.Sha256 => new DotNetHasher(algorithm, HashAlgorithmName.SHA256),
        HashAlgorithmKind.Sha384 => new DotNetHasher(algorithm, HashAlgorithmName.SHA384),
        HashAlgorithmKind.Sha512 => new DotNetHasher(algorithm, HashAlgorithmName.SHA512),
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, null),
    };

    public abstract void Append(ReadOnlySpan<byte> data);

    /// <summary>Returns the digest and resets the hasher so it can be reused.</summary>
    public abstract byte[] GetHashAndReset();

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
    }

    private sealed class DotNetHasher(HashAlgorithmKind kind, HashAlgorithmName name) : IncrementalHasher(kind)
    {
        private readonly IncrementalHash _hash = IncrementalHash.CreateHash(name);

        public override void Append(ReadOnlySpan<byte> data) => _hash.AppendData(data);

        public override byte[] GetHashAndReset() => _hash.GetHashAndReset();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _hash.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
