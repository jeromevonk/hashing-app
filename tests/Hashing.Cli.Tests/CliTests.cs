using System.Text;
using System.Text.Json;
using Hashing.Cli;

namespace Hashing.Cli.Tests;

public sealed class CliTests : IDisposable
{
    private const string Sha256OfAbc = "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";
    private const string Md5OfAbc = "900150983cd24fb0d6963f7d28e17f72";
    private const string Sha256OfEmpty = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("hashing-cli-tests-");
    private readonly string _previousDirectory = Environment.CurrentDirectory;

    public CliTests()
    {
        // Checksum files hold relative names, so run every test inside the temporary folder.
        Environment.CurrentDirectory = _directory.FullName;
        File.WriteAllText("abc.txt", "abc");
        File.WriteAllBytes("empty.bin", []);
    }

    public void Dispose()
    {
        Environment.CurrentDirectory = _previousDirectory;
        _directory.Delete(recursive: true);
    }

    private sealed record Run(int ExitCode, string Output, string Error)
    {
        // Remove '\r' before dropping blank lines: on Windows a blank line arrives as "\r".
        public string[] Lines => Output.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToArray();
    }

    private static async Task<Run> RunWithInputAsync(string? standardInput, params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var cli = new Cli(output, error, () => new MemoryStream(Encoding.UTF8.GetBytes(standardInput ?? "")), showProgress: false);
        var exitCode = await cli.RunAsync(args, CancellationToken.None);
        return new Run(exitCode, output.ToString(), error.ToString());
    }

    private static Task<Run> RunAsync(params string[] args) => RunWithInputAsync(null, args);

    [Fact]
    public async Task Default_is_sha256_in_sha256sum_format()
    {
        var run = await RunAsync("abc.txt");

        Assert.Equal(0, run.ExitCode);
        Assert.Equal([$"{Sha256OfAbc}  abc.txt"], run.Lines);
    }

    [Fact]
    public async Task Several_files_give_one_line_each()
    {
        var run = await RunAsync("abc.txt", "empty.bin");

        Assert.Equal([$"{Sha256OfAbc}  abc.txt", $"{Sha256OfEmpty}  empty.bin"], run.Lines);
    }

    [Fact]
    public async Task Several_algorithms_use_the_tag_format()
    {
        var run = await RunAsync("-a", "md5,sha256", "abc.txt");

        Assert.Equal([$"MD5 (abc.txt) = {Md5OfAbc}", $"SHA256 (abc.txt) = {Sha256OfAbc}"], run.Lines);
    }

    [Fact]
    public async Task All_gives_five_hashes()
    {
        var run = await RunAsync("--all", "abc.txt");

        Assert.Equal(5, run.Lines.Length);
    }

    [Fact]
    public async Task Upper_case_option()
    {
        var run = await RunAsync("--upper", "-a", "md5", "abc.txt");

        Assert.Equal([$"{Md5OfAbc.ToUpperInvariant()}  abc.txt"], run.Lines);
    }

    [Fact]
    public async Task Dash_reads_standard_input()
    {
        var run = await RunWithInputAsync("abc", "-");

        Assert.Equal([$"{Sha256OfAbc}  -"], run.Lines);
    }

    [Theory]
    [InlineData("--text", "abc")]
    [InlineData("--hex", "61 62 63")]
    [InlineData("--hex", "616263")]
    public async Task Text_and_hex_input_print_just_the_hash(string option, string value)
    {
        var run = await RunAsync(option, value, "-a", "md5");

        Assert.Equal(0, run.ExitCode);
        Assert.Equal([Md5OfAbc], run.Lines);
    }

    [Fact]
    public async Task Invalid_hex_is_a_usage_error()
    {
        var run = await RunAsync("--hex", "6162x");

        Assert.Equal(2, run.ExitCode);
        Assert.Contains("hexadecimal", run.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Missing_file_is_reported_and_others_still_hashed()
    {
        var run = await RunAsync("missing.txt", "abc.txt");

        Assert.Equal(3, run.ExitCode);
        Assert.Equal([$"{Sha256OfAbc}  abc.txt"], run.Lines);
        Assert.Contains("missing.txt: No such file or directory", run.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Directory_is_reported()
    {
        Directory.CreateDirectory("folder");

        var run = await RunAsync("folder");

        Assert.Equal(3, run.ExitCode);
        Assert.Contains("folder: is a directory", run.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(Sha256OfAbc)]
    [InlineData("BA7816BF 8F01CFEA 414140DE 5DAE2223 B00361A3 96177A9C B410FF61 F20015AD")]
    [InlineData(Md5OfAbc)]
    public async Task Verify_accepts_a_matching_hash_in_any_case_or_spacing(string hash)
    {
        var run = await RunAsync("abc.txt", "--verify", hash);

        Assert.Equal(0, run.ExitCode);
        Assert.StartsWith("abc.txt: OK", run.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Verify_rejects_a_different_hash()
    {
        var run = await RunAsync("abc.txt", "--verify", Sha256OfEmpty);

        Assert.Equal(1, run.ExitCode);
        Assert.StartsWith("abc.txt: FAILED", run.Output, StringComparison.Ordinal);
        Assert.Contains(Sha256OfAbc, run.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Verify_quiet_prints_nothing()
    {
        var run = await RunAsync("-q", "abc.txt", "--verify", Sha256OfEmpty);

        Assert.Equal(1, run.ExitCode);
        Assert.Equal("", run.Output);
    }

    [Fact]
    public async Task Verify_with_a_hash_of_unknown_length_is_a_usage_error()
    {
        var run = await RunAsync("abc.txt", "--verify", "abcd");

        Assert.Equal(2, run.ExitCode);
    }

    [Fact]
    public async Task Output_can_be_checked_again()
    {
        var hashed = await RunAsync("abc.txt", "empty.bin");
        await File.WriteAllTextAsync("SHA256SUMS", hashed.Output);

        var run = await RunAsync("-c", "SHA256SUMS");

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(["abc.txt: OK", "empty.bin: OK"], run.Lines);
    }

    [Fact]
    public async Task Check_reads_tag_lines_with_mixed_algorithms()
    {
        await File.WriteAllTextAsync("SUMS", $"MD5 (abc.txt) = {Md5OfAbc}\nSHA256 (empty.bin) = {Sha256OfEmpty}\n");

        var run = await RunAsync("--check", "SUMS");

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(["abc.txt: OK", "empty.bin: OK"], run.Lines);
    }

    [Fact]
    public async Task Check_reports_changed_and_missing_files()
    {
        await File.WriteAllTextAsync("SUMS", $"{Sha256OfEmpty}  abc.txt\n{Sha256OfEmpty}  gone.txt\n{Sha256OfEmpty}  empty.bin\nnot a checksum line\n");

        var run = await RunAsync("-c", "SUMS");

        Assert.Equal(1, run.ExitCode);
        Assert.Equal(["abc.txt: FAILED", "gone.txt: FAILED open or read", "empty.bin: OK"], run.Lines);
        Assert.Contains("1 line is improperly formatted", run.Error, StringComparison.Ordinal);
        Assert.Contains("1 computed checksum did NOT match", run.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Check_quiet_hides_successes()
    {
        await File.WriteAllTextAsync("SUMS", $"{Sha256OfAbc}  abc.txt\n{Sha256OfAbc}  empty.bin\n");

        var run = await RunAsync("-q", "-c", "SUMS");

        Assert.Equal(["empty.bin: FAILED"], run.Lines);
    }

    [Fact]
    public async Task Check_of_a_file_without_checksums_fails()
    {
        await File.WriteAllTextAsync("SUMS", "hello\n");

        var run = await RunAsync("-c", "SUMS");

        Assert.Equal(1, run.ExitCode);
        Assert.Contains("no properly formatted checksum lines", run.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Report_has_the_windows_app_layout()
    {
        var run = await RunAsync("--report", "-a", "md5", "abc.txt", "missing.txt");

        Assert.Equal(3, run.ExitCode);
        var lines = run.Lines;
        Assert.Equal("File      : abc.txt", lines[0]);
        Assert.Equal("Size      : 3 bytes", lines[1]);
        Assert.StartsWith("Last write: ", lines[2], StringComparison.Ordinal);
        Assert.Equal($"MD5       : {Md5OfAbc.ToUpperInvariant()}", lines[3]);
        Assert.Equal("File      : missing.txt", lines[4]);
        Assert.Equal("!Failed!  : No such file or directory", lines[5]);
    }

    [Fact]
    public async Task Report_refuses_several_algorithms()
    {
        var run = await RunAsync("--report", "--all", "abc.txt");

        Assert.Equal(2, run.ExitCode);
    }

    [Fact]
    public async Task Json_output_is_valid_json()
    {
        var run = await RunAsync("--json", "-a", "md5", "abc.txt", "missing.txt");

        using var document = JsonDocument.Parse(run.Output);
        var items = document.RootElement.EnumerateArray().ToList();
        Assert.Equal("abc.txt", items[0].GetProperty("file").GetString());
        Assert.Equal(Md5OfAbc, items[0].GetProperty("hashes").GetProperty("md5").GetString());
        Assert.Equal("No such file or directory", items[1].GetProperty("error").GetString());
    }

    [Theory]
    [InlineData]
    [InlineData("-a")]
    [InlineData("-a", "crc32", "abc.txt")]
    [InlineData("--bogus", "abc.txt")]
    [InlineData("--text", "a", "abc.txt")]
    [InlineData("--verify", Md5OfAbc, "abc.txt", "empty.bin")]
    [InlineData("--tag=yes", "abc.txt")]
    public async Task Invalid_arguments_exit_with_2(params string[] args)
    {
        var run = await RunAsync(args);

        Assert.Equal(2, run.ExitCode);
        Assert.StartsWith("hashing-cli: ", run.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Option_values_can_follow_an_equals_sign()
    {
        var run = await RunAsync("--algorithm=md5", "abc.txt");

        Assert.Equal([$"{Md5OfAbc}  abc.txt"], run.Lines);
    }

    [Fact]
    public async Task Double_dash_allows_file_names_starting_with_a_dash()
    {
        File.WriteAllText("-odd.txt", "abc");

        var run = await RunAsync("--", "-odd.txt");

        Assert.Equal([$"{Sha256OfAbc}  -odd.txt"], run.Lines);
    }

    [Fact]
    public async Task Help_and_version()
    {
        var help = await RunAsync("--help");
        var version = await RunAsync("--version");

        Assert.Equal(0, help.ExitCode);
        Assert.Contains("Usage:", help.Output, StringComparison.Ordinal);
        Assert.Equal(0, version.ExitCode);
        Assert.StartsWith("hashing-cli 2.", version.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cancellation_exits_with_130()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        using var output = new StringWriter();
        using var error = new StringWriter();
        var cli = new Cli(output, error, () => new MemoryStream(), showProgress: false);

        var exitCode = await cli.RunAsync(["abc.txt"], cts.Token);

        Assert.Equal(130, exitCode);
    }
}
