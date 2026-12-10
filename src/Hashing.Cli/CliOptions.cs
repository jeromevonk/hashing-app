using Hashing.Core;

namespace Hashing.Cli;

internal enum OutputFormat
{
    /// <summary>coreutils style: "hash  file" for one algorithm, "SHA256 (file) = hash" for several.</summary>
    Default,

    /// <summary>Always "SHA256 (file) = hash".</summary>
    Tag,

    /// <summary>The multiple-files report of the Windows app.</summary>
    Report,

    Json,
}

/// <summary>The parsed command line.</summary>
internal sealed class CliOptions
{
    public List<HashAlgorithmKind> Algorithms { get; } = [];

    public List<string> Files { get; } = [];

    public string? CheckFile { get; set; }

    public string? VerifyHash { get; set; }

    public string? Text { get; set; }

    public string? HexInput { get; set; }

    public OutputFormat Format { get; set; }

    public bool UpperCase { get; set; }

    public bool Quiet { get; set; }

    public bool ShowHelp { get; set; }

    public bool ShowVersion { get; set; }

    /// <summary>The algorithms to use: the ones given, or SHA-256.</summary>
    public IReadOnlyList<HashAlgorithmKind> EffectiveAlgorithms =>
        Algorithms.Count > 0 ? Algorithms.Distinct().ToList() : [HashAlgorithmKind.Sha256];

    /// <summary>Parses the arguments. Returns null and sets <paramref name="error"/> when they are invalid.</summary>
    public static CliOptions? Parse(IReadOnlyList<string> args, out string? error)
    {
        var options = new CliOptions();
        error = null;
        var onlyFilesFromHere = false;

        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];

            if (onlyFilesFromHere || arg == "-" || !arg.StartsWith('-'))
            {
                options.Files.Add(arg);
                continue;
            }

            if (arg == "--")
            {
                onlyFilesFromHere = true;
                continue;
            }

            // Accept "--option=value" as well as "--option value".
            string? inlineValue = null;
            var equals = arg.IndexOf('=', StringComparison.Ordinal);
            if (arg.StartsWith("--", StringComparison.Ordinal) && equals > 0)
            {
                inlineValue = arg[(equals + 1)..];
                arg = arg[..equals];
            }

            string? TakeValue()
            {
                if (inlineValue is not null)
                {
                    return inlineValue;
                }

                if (i + 1 < args.Count)
                {
                    return args[++i];
                }

                return null;
            }

            switch (arg)
            {
                case "-h" or "--help" or "-?" or "/?":
                    options.ShowHelp = true;
                    break;

                case "--version":
                    options.ShowVersion = true;
                    break;

                case "-a" or "--algorithm":
                {
                    var value = TakeValue();
                    if (value is null)
                    {
                        error = $"{arg} needs an algorithm name.";
                        return null;
                    }

                    foreach (var name in value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (!HashAlgorithms.TryParse(name, out var algorithm))
                        {
                            error = $"Unknown algorithm '{name}'. Use one of: {string.Join(", ", HashAlgorithms.All.Select(a => a.CliName()))}.";
                            return null;
                        }

                        options.Algorithms.Add(algorithm);
                    }

                    break;
                }

                case "--all":
                    options.Algorithms.AddRange(HashAlgorithms.All);
                    break;

                case "-c" or "--check":
                    options.CheckFile = TakeValue();
                    if (options.CheckFile is null)
                    {
                        error = $"{arg} needs the name of a checksum file.";
                        return null;
                    }

                    break;

                case "--verify":
                    options.VerifyHash = TakeValue();
                    if (options.VerifyHash is null)
                    {
                        error = "--verify needs the expected hash.";
                        return null;
                    }

                    break;

                case "--text":
                    options.Text = TakeValue();
                    if (options.Text is null)
                    {
                        error = "--text needs the text to hash.";
                        return null;
                    }

                    break;

                case "--hex":
                    options.HexInput = TakeValue();
                    if (options.HexInput is null)
                    {
                        error = "--hex needs the bytes to hash, written in hexadecimal.";
                        return null;
                    }

                    break;

                case "--tag":
                    options.Format = OutputFormat.Tag;
                    break;

                case "--report":
                    options.Format = OutputFormat.Report;
                    break;

                case "--json":
                    options.Format = OutputFormat.Json;
                    break;

                case "--upper":
                    options.UpperCase = true;
                    break;

                case "-q" or "--quiet":
                    options.Quiet = true;
                    break;

                default:
                    error = $"Unknown option '{arg}'. Run 'hashing-cli --help' for the list of options.";
                    return null;
            }

            if (inlineValue is not null && arg is not ("-a" or "--algorithm" or "-c" or "--check" or "--verify" or "--text" or "--hex"))
            {
                error = $"{arg} does not take a value.";
                return null;
            }
        }

        error = options.Validate();
        return error is null ? options : null;
    }

    private string? Validate()
    {
        if (ShowHelp || ShowVersion)
        {
            return null;
        }

        var inputs = (Files.Count > 0 ? 1 : 0) + (Text is not null ? 1 : 0) + (HexInput is not null ? 1 : 0) + (CheckFile is not null ? 1 : 0);
        if (inputs == 0)
        {
            return "Nothing to hash. Give one or more files, '-' for standard input, --text, --hex or --check.";
        }

        if (inputs > 1)
        {
            return "Use only one kind of input: files, --text, --hex or --check.";
        }

        if (VerifyHash is not null)
        {
            if (CheckFile is not null)
            {
                return "--verify and --check cannot be used together.";
            }

            if (Files.Count > 1)
            {
                return "--verify works with a single file.";
            }

            if (!HashVerifier.TryIdentifyAlgorithm(VerifyHash, out _))
            {
                return "The hash given to --verify is not a valid MD5, SHA-1 or SHA-2 hash.";
            }
        }

        if (Format == OutputFormat.Report && EffectiveAlgorithms.Count > 1)
        {
            return "--report works with one algorithm at a time.";
        }

        return null;
    }
}
