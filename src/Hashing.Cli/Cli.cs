using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Hashing.Core;

namespace Hashing.Cli;

/// <summary>Exit codes of the command-line tool.</summary>
internal static class ExitCodes
{
    public const int Success = 0;

    /// <summary>A hash did not match (--verify, --check).</summary>
    public const int Mismatch = 1;

    /// <summary>Invalid arguments.</summary>
    public const int Usage = 2;

    /// <summary>At least one file could not be read.</summary>
    public const int ReadError = 3;

    /// <summary>Interrupted with Ctrl+C (128 + SIGINT, as shells report it).</summary>
    public const int Cancelled = 130;
}

/// <summary>
/// The command-line tool. Everything goes through the writers and the stream passed in,
/// so tests can run it without starting a process.
/// </summary>
internal sealed class Cli(TextWriter output, TextWriter error, Func<Stream> openStandardInput, bool showProgress)
{
    /// <summary>Files smaller than this finish too fast for a progress display to be useful.</summary>
    private const long ProgressThreshold = 256L * 1024 * 1024;

    public async Task<int> RunAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
    {
        var options = CliOptions.Parse(args, out var parseError);
        if (options is null)
        {
            await error.WriteLineAsync($"hashing-cli: {parseError}").ConfigureAwait(false);
            return ExitCodes.Usage;
        }

        if (options.ShowHelp)
        {
            await output.WriteAsync(HelpText).ConfigureAwait(false);
            return ExitCodes.Success;
        }

        if (options.ShowVersion)
        {
            await output.WriteLineAsync($"hashing-cli {Version}").ConfigureAwait(false);
            return ExitCodes.Success;
        }

        try
        {
            if (options.CheckFile is not null)
            {
                return await CheckAsync(options, cancellationToken).ConfigureAwait(false);
            }

            if (options.VerifyHash is not null)
            {
                return await VerifyAsync(options, cancellationToken).ConfigureAwait(false);
            }

            return await HashAsync(options, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            ClearProgress();
            await error.WriteLineAsync("hashing-cli: cancelled").ConfigureAwait(false);
            return ExitCodes.Cancelled;
        }
    }

    public static string Version =>
        typeof(Cli).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
            .OfType<System.Reflection.AssemblyInformationalVersionAttribute>()
            .FirstOrDefault()?.InformationalVersion.Split('+')[0] ?? "?";

    // ---------------------------------------------------------------------------------------
    // Plain hashing
    // ---------------------------------------------------------------------------------------

    private async Task<int> HashAsync(CliOptions options, CancellationToken cancellationToken)
    {
        var algorithms = options.EffectiveAlgorithms;

        if (options.Text is not null || options.HexInput is not null)
        {
            byte[] data;
            if (options.Text is not null)
            {
                data = Encoding.UTF8.GetBytes(options.Text);
            }
            else if (!Hex.TryParse(options.HexInput, out data))
            {
                await error.WriteLineAsync("hashing-cli: --hex accepts only hexadecimal digits (0-9, a-f), two per byte; spaces are ignored.").ConfigureAwait(false);
                return ExitCodes.Usage;
            }

            var hashes = algorithms.ToDictionary(a => a, a => Hasher.Hash(a, data));
            await WriteResultsAsync(options, [new Result(null, hashes, null)]).ConfigureAwait(false);
            return ExitCodes.Success;
        }

        var results = new List<Result>();
        foreach (var file in options.Files)
        {
            var result = await HashOneAsync(file, algorithms, cancellationToken).ConfigureAwait(false);
            if (result.Error is not null)
            {
                await error.WriteLineAsync($"hashing-cli: {file}: {result.Error}").ConfigureAwait(false);
            }

            results.Add(result);

            // Stream the simple formats so long runs show results as they come.
            if (options.Format is OutputFormat.Default or OutputFormat.Tag && result.Hashes is not null)
            {
                await WriteResultsAsync(options, [result]).ConfigureAwait(false);
            }
        }

        if (options.Format is OutputFormat.Report or OutputFormat.Json)
        {
            await WriteResultsAsync(options, results).ConfigureAwait(false);
        }

        return results.Any(r => r.Error is not null) ? ExitCodes.ReadError : ExitCodes.Success;
    }

    private sealed record Result(string? File, IReadOnlyDictionary<HashAlgorithmKind, byte[]>? Hashes, string? Error);

    private async Task<Result> HashOneAsync(string file, IReadOnlyList<HashAlgorithmKind> algorithms, CancellationToken cancellationToken)
    {
        try
        {
            if (file == "-")
            {
                await using var stdin = openStandardInput();
                return new Result(file, await Hasher.HashStreamAsync(stdin, algorithms, null, cancellationToken).ConfigureAwait(false), null);
            }

            if (Directory.Exists(file))
            {
                return new Result(file, null, "is a directory");
            }

            await using var stream = Hasher.OpenForHashing(file);
            var progress = showProgress && stream.Length >= ProgressThreshold ? new ProgressPrinter(this, file) : null;
            var hashes = await Hasher.HashStreamAsync(stream, algorithms, progress, cancellationToken).ConfigureAwait(false);
            ClearProgress();
            return new Result(file, hashes, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            ClearProgress();
            return new Result(file, null, Describe(ex));
        }
    }

    private async Task WriteResultsAsync(CliOptions options, IReadOnlyList<Result> results)
    {
        var algorithms = options.EffectiveAlgorithms;

        switch (options.Format)
        {
            case OutputFormat.Default or OutputFormat.Tag:
                foreach (var result in results.Where(r => r.Hashes is not null))
                {
                    foreach (var algorithm in algorithms)
                    {
                        var hash = Hex.Format(result.Hashes![algorithm], options.UpperCase);
                        string line;
                        if (result.File is null)
                        {
                            // --text / --hex: there is no file name to show.
                            line = algorithms.Count == 1 && options.Format == OutputFormat.Default
                                ? hash
                                : $"{algorithm.TagName()} = {hash}";
                        }
                        else
                        {
                            var checksum = new ChecksumLine(algorithm, hash, result.File);
                            line = algorithms.Count == 1 && options.Format == OutputFormat.Default
                                ? checksum.ToGnuFormat(options.UpperCase)
                                : checksum.ToBsdFormat(options.UpperCase);
                        }

                        await output.WriteLineAsync(line).ConfigureAwait(false);
                    }
                }

                break;

            case OutputFormat.Report:
            {
                var algorithm = algorithms[0];
                var entries = results.Select(r => r.File is null or "-"
                    ? new FileHashEntry(r.File ?? "-", HashOrNull(r, algorithm), r.Error)
                    : FileHashEntry.WithFileDetails(r.File, HashOrNull(r, algorithm), r.Error, FileHashEntry.ReadFileVersion(r.File)));
                await output.WriteLineAsync(Reports.MultipleFiles(entries, algorithm, Environment.NewLine)).ConfigureAwait(false);
                break;
            }

            case OutputFormat.Json:
                await output.WriteLineAsync(ToJson(results, algorithms, options.UpperCase)).ConfigureAwait(false);
                break;

            default:
                throw new UnreachableException();
        }
    }

    private static string? HashOrNull(Result result, HashAlgorithmKind algorithm) =>
        result.Hashes is null ? null : Hex.Format(result.Hashes[algorithm]);

    private static string ToJson(IReadOnlyList<Result> results, IReadOnlyList<HashAlgorithmKind> algorithms, bool upperCase)
    {
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer, new JsonWriterOptions { Indented = true }))
        {
            json.WriteStartArray();
            foreach (var result in results)
            {
                json.WriteStartObject();
                if (result.File is not null)
                {
                    json.WriteString("file", result.File);
                }

                if (result.Hashes is not null)
                {
                    json.WriteStartObject("hashes");
                    foreach (var algorithm in algorithms)
                    {
                        json.WriteString(algorithm.CliName(), Hex.Format(result.Hashes[algorithm], upperCase));
                    }

                    json.WriteEndObject();
                }
                else
                {
                    json.WriteString("error", result.Error);
                }

                json.WriteEndObject();
            }

            json.WriteEndArray();
        }

        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    // ---------------------------------------------------------------------------------------
    // --verify
    // ---------------------------------------------------------------------------------------

    private async Task<int> VerifyAsync(CliOptions options, CancellationToken cancellationToken)
    {
        HashVerifier.TryIdentifyAlgorithm(options.VerifyHash, out var algorithm);

        byte[] actual;
        string name;
        if (options.Text is not null || options.HexInput is not null)
        {
            byte[] data;
            if (options.Text is not null)
            {
                data = Encoding.UTF8.GetBytes(options.Text);
            }
            else if (!Hex.TryParse(options.HexInput, out data))
            {
                await error.WriteLineAsync("hashing-cli: --hex accepts only hexadecimal digits (0-9, a-f), two per byte; spaces are ignored.").ConfigureAwait(false);
                return ExitCodes.Usage;
            }

            actual = Hasher.Hash(algorithm, data);
            name = options.Text is not null ? "text" : "bytes";
        }
        else
        {
            name = options.Files[0];
            var result = await HashOneAsync(name, [algorithm], cancellationToken).ConfigureAwait(false);
            if (result.Error is not null)
            {
                await error.WriteLineAsync($"hashing-cli: {name}: {result.Error}").ConfigureAwait(false);
                return ExitCodes.ReadError;
            }

            actual = result.Hashes![algorithm];
        }

        var matches = HashVerifier.Matches(options.VerifyHash, actual);
        if (!options.Quiet)
        {
            if (matches)
            {
                await output.WriteLineAsync($"{name}: OK ({algorithm.DisplayName()} matches)").ConfigureAwait(false);
            }
            else
            {
                await output.WriteLineAsync($"{name}: FAILED ({algorithm.DisplayName()} does not match)").ConfigureAwait(false);
                await output.WriteLineAsync($"  expected: {Hex.Format(Convert.FromHexString(Hex.RemoveWhitespace(options.VerifyHash!)), options.UpperCase)}").ConfigureAwait(false);
                await output.WriteLineAsync($"  actual:   {Hex.Format(actual, options.UpperCase)}").ConfigureAwait(false);
            }
        }

        return matches ? ExitCodes.Success : ExitCodes.Mismatch;
    }

    // ---------------------------------------------------------------------------------------
    // --check
    // ---------------------------------------------------------------------------------------

    private async Task<int> CheckAsync(CliOptions options, CancellationToken cancellationToken)
    {
        string[] lines;
        try
        {
            if (options.CheckFile == "-")
            {
                await using var stdin = openStandardInput();
                using var reader = new StreamReader(stdin);
                lines = (await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false)).Split('\n');
            }
            else
            {
                lines = await File.ReadAllLinesAsync(options.CheckFile!, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            await error.WriteLineAsync($"hashing-cli: {options.CheckFile}: {Describe(ex)}").ConfigureAwait(false);
            return ExitCodes.ReadError;
        }

        HashAlgorithmKind? expectedAlgorithm = options.Algorithms.Count == 1 ? options.Algorithms[0] : null;
        int malformed = 0, mismatched = 0, unreadable = 0, ok = 0;

        foreach (var text in lines)
        {
            if (string.IsNullOrWhiteSpace(text) || text.TrimStart().StartsWith('#'))
            {
                continue;
            }

            if (!ChecksumLine.TryParse(text, expectedAlgorithm, out var line))
            {
                malformed++;
                continue;
            }

            var result = await HashOneAsync(line!.FileName, [line.Algorithm], cancellationToken).ConfigureAwait(false);
            if (result.Error is not null)
            {
                unreadable++;
                await error.WriteLineAsync($"hashing-cli: {line.FileName}: {result.Error}").ConfigureAwait(false);
                await output.WriteLineAsync($"{line.FileName}: FAILED open or read").ConfigureAwait(false);
            }
            else if (HashVerifier.Matches(line.Hash, result.Hashes![line.Algorithm]))
            {
                ok++;
                if (!options.Quiet)
                {
                    await output.WriteLineAsync($"{line.FileName}: OK").ConfigureAwait(false);
                }
            }
            else
            {
                mismatched++;
                await output.WriteLineAsync($"{line.FileName}: FAILED").ConfigureAwait(false);
            }
        }

        if (ok + mismatched + unreadable == 0)
        {
            await error.WriteLineAsync($"hashing-cli: {options.CheckFile}: no properly formatted checksum lines found").ConfigureAwait(false);
            return ExitCodes.Mismatch;
        }

        if (malformed > 0)
        {
            await error.WriteLineAsync($"hashing-cli: WARNING: {Plural(malformed, "line is", "lines are")} improperly formatted").ConfigureAwait(false);
        }

        if (unreadable > 0)
        {
            await error.WriteLineAsync($"hashing-cli: WARNING: {Plural(unreadable, "listed file", "listed files")} could not be read").ConfigureAwait(false);
        }

        if (mismatched > 0)
        {
            await error.WriteLineAsync($"hashing-cli: WARNING: {Plural(mismatched, "computed checksum", "computed checksums")} did NOT match").ConfigureAwait(false);
        }

        return mismatched + unreadable == 0 ? ExitCodes.Success : ExitCodes.Mismatch;
    }

    private static string Plural(int count, string singular, string plural) => $"{count} {(count == 1 ? singular : plural)}";

    // ---------------------------------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------------------------------

    private static string Describe(Exception ex) => ex switch
    {
        FileNotFoundException or DirectoryNotFoundException => "No such file or directory",
        UnauthorizedAccessException => "Permission denied",
        _ => ex.Message,
    };

    private int _progressWidth;

    private void ShowProgress(string text)
    {
        error.Write("\r" + text.PadRight(_progressWidth));
        _progressWidth = Math.Max(_progressWidth, text.Length);
    }

    private void ClearProgress()
    {
        if (_progressWidth > 0)
        {
            // Overwrite with spaces instead of ANSI codes, which older Windows consoles print literally.
            error.Write("\r" + new string(' ', _progressWidth) + "\r");
            _progressWidth = 0;
        }
    }

    /// <summary>Shows "[ 42%] file" on one line of standard error, rewritten in place.</summary>
    private sealed class ProgressPrinter(Cli owner, string file) : IProgress<HashProgress>
    {
        public void Report(HashProgress value) => owner.ShowProgress($"[{value.Percent,3}%] {file}");
    }

    private const string HelpText = """
        hashing-cli - compute and verify MD5, SHA-1 and SHA-2 hashes

        Usage:
          hashing-cli [options] <file>...       hash files ('-' reads standard input)
          hashing-cli <file> --verify <hash>    check a file against a published hash
          hashing-cli -c <checksum file>        check the files listed in a checksum file
          hashing-cli --text <text>             hash text (UTF-8)
          hashing-cli --hex <hex bytes>         hash bytes written in hexadecimal

        Options:
          -a, --algorithm <name>  md5, sha1, sha256, sha384 or sha512.
                                  Repeat it or separate names with commas. Default: sha256.
              --all               use every algorithm
              --verify <hash>     compare with this hash; the algorithm is detected from its length.
                                  Case and spaces do not matter.
          -c, --check <file>      read lines like 'hash  file' (sha256sum) or 'SHA256 (file) = hash'
                                  and check each file
              --tag               write 'SHA256 (file) = hash' lines
              --report            write the report of the Windows app (one algorithm)
              --json              write JSON
              --upper             write hashes in upper case
          -q, --quiet             with --verify or --check, print only failures
          -h, --help              show this help
              --version           show the version

        Output:
          With one algorithm, lines are 'hash  file', the format of sha256sum, so the output can be
          checked later with 'hashing-cli -c' or 'sha256sum -c'. With several algorithms, or with --tag,
          lines are 'SHA256 (file) = hash'.

        Exit codes:
          0  success
          1  a hash did not match, or a file listed in --check could not be read
          2  invalid arguments
          3  a file could not be read

        Examples:
          hashing-cli ubuntu.iso
          hashing-cli -a md5,sha1 *.zip
          hashing-cli setup.exe --verify 15A40A551C7B973C6EDFB82907C1113C897F4D383C6395E9393E65A546F3CD48
          hashing-cli *.iso > SHA256SUMS && hashing-cli -c SHA256SUMS

        """;
}
