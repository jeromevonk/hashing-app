using System.Globalization;
using System.Text;

namespace Hashing.Core;

/// <summary>The result of hashing one file for the multiple-files report.</summary>
/// <param name="Path">Full path of the file.</param>
/// <param name="Hash">Upper-case hex hash, or null when hashing failed.</param>
/// <param name="Error">Why hashing failed, or null.</param>
/// <param name="Size">File size in bytes, when known.</param>
/// <param name="LastWriteTime">Last modification time, when known.</param>
/// <param name="FileVersion">Version resource of .exe and .dll files (Windows), when present.</param>
public sealed record FileHashEntry(
    string Path,
    string? Hash,
    string? Error,
    long? Size = null,
    DateTime? LastWriteTime = null,
    string? FileVersion = null)
{
    public bool Succeeded => Hash is not null;

    /// <summary>
    /// The version resource of a Windows .exe or .dll ("1.2.3.4"), as version 1.5 showed it in the
    /// multiple-files report. Null for other files and on other systems.
    /// </summary>
    public static string? ReadFileVersion(string path)
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        var extension = System.IO.Path.GetExtension(path);
        if (!extension.Equals(".exe", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".dll", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        try
        {
            var version = System.Diagnostics.FileVersionInfo.GetVersionInfo(path).FileVersion;
            return string.IsNullOrWhiteSpace(version) ? null : version;
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

    /// <summary>Reads size and last write time from disk. Leaves them empty if the file can't be read.</summary>
    public static FileHashEntry WithFileDetails(string path, string? hash, string? error, string? fileVersion = null)
    {
        try
        {
            var info = new FileInfo(path);
            return new FileHashEntry(path, hash, error, info.Length, info.LastWriteTime, fileVersion);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return new FileHashEntry(path, hash, error, FileVersion: fileVersion);
        }
    }
}

/// <summary>Text reports in the same layout version 1.5 produced.</summary>
public static class Reports
{
    /// <summary>
    /// The "Save all to text file" report of the single-file tab:
    /// <code>
    /// File    : setup.exe
    /// Path    : C:\Downloads
    /// MD5     : ...
    /// SHA-256 : ...
    /// </code>
    /// Only the hashes that were calculated are listed, in the usual algorithm order.
    /// </summary>
    public static string SingleFile(string filePath, IReadOnlyDictionary<HashAlgorithmKind, string> hashes, string newLine = "\r\n")
    {
        ArgumentNullException.ThrowIfNull(hashes);
        var builder = new StringBuilder();
        builder.Append("File    : ").Append(Path.GetFileName(filePath)).Append(newLine);
        builder.Append("Path    : ").Append(Path.GetDirectoryName(filePath)).Append(newLine);
        foreach (var algorithm in HashAlgorithms.All)
        {
            if (hashes.TryGetValue(algorithm, out var hash) && !string.IsNullOrEmpty(hash))
            {
                builder.Append(algorithm.DisplayName().PadRight(8)).Append(": ").Append(hash).Append(newLine);
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// The result text of the multiple-files tab. Files are separated by a blank line:
    /// <code>
    /// File      : setup.exe
    /// Version   : 1.2.3.4
    /// Size      : 1024 bytes
    /// Last write: 01/02/2026 10:00:00
    /// SHA256    : ...
    /// </code>
    /// </summary>
    public static string MultipleFiles(
        IEnumerable<FileHashEntry> entries,
        HashAlgorithmKind algorithm,
        string newLine = "\r\n",
        IFormatProvider? culture = null)
    {
        ArgumentNullException.ThrowIfNull(entries);
        culture ??= CultureInfo.CurrentCulture;
        var blocks = new List<string>();

        foreach (var entry in entries)
        {
            var block = new StringBuilder();
            block.Append("File      : ").Append(Path.GetFileName(entry.Path));
            if (entry.Succeeded)
            {
                if (!string.IsNullOrEmpty(entry.FileVersion))
                {
                    block.Append(newLine).Append("Version   : ").Append(entry.FileVersion);
                }

                if (entry.Size is { } size)
                {
                    block.Append(newLine).Append("Size      : ").Append(size.ToString(CultureInfo.InvariantCulture)).Append(" bytes");
                }

                if (entry.LastWriteTime is { } lastWrite)
                {
                    block.Append(newLine).Append("Last write: ").Append(lastWrite.ToString(culture));
                }

                block.Append(newLine).Append(AlgorithmLabel(algorithm)).Append(entry.Hash);
            }
            else
            {
                block.Append(newLine).Append("!Failed!  : ").Append(entry.Error);
            }

            blocks.Add(block.ToString());
        }

        return string.Join(newLine + newLine, blocks);
    }

    /// <summary>Adds the "Generated at" header that version 1.5 wrote when saving the multiple-files result.</summary>
    public static string WithGeneratedHeader(string report, DateTime generatedAt, string newLine = "\r\n", IFormatProvider? culture = null) =>
        "Generated at " + generatedAt.ToString(culture ?? CultureInfo.CurrentCulture) + newLine + newLine + report + newLine;

    /// <summary>"SHA256    : " — the algorithm name padded so every value starts in column 13.</summary>
    private static string AlgorithmLabel(HashAlgorithmKind algorithm) => algorithm.TagName().PadRight(10) + ": ";
}
