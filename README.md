# hashing-app

#ashing is a free Windows application for calculating and verifying cryptographic hashes: MD5, SHA-1 and SHA-2
(SHA-256, SHA-384, SHA-512). Version 2.0 also comes as a command-line tool, `hashing-cli`, for Windows,
Linux and macOS.

* App [home page](https://hashingapp.github.io/)
* [Downloads](https://github.com/jeromevonk/hashing-app/releases/latest)

Version 2.0 is a rewrite in C# on .NET 10. The source of version 1.5 (C++/CLI) is in the
[`v1.5` tag](https://github.com/jeromevonk/hashing-app/tree/v1.5), and its binaries in the
[1.5 release](https://github.com/jeromevonk/hashing-app/releases/tag/v1.5). See [docs/ROADMAP.md](docs/ROADMAP.md).

## Command line

```
hashing-cli ubuntu.iso                   # SHA-256, in the format of sha256sum
hashing-cli -a md5,sha1 *.zip            # several algorithms
hashing-cli setup.exe --verify <hash>    # compare with a published hash (any case, spaces ignored)
hashing-cli *.iso > SHA256SUMS           # write a checksum file...
hashing-cli -c SHA256SUMS                # ...and check it later (sha256sum -c can read it too)
hashing-cli --text "hello" -a md5        # hash text; --hex for bytes in hexadecimal
```

`hashing-cli --help` lists every option. Exit codes: 0 success, 1 mismatch, 2 invalid arguments, 3 unreadable file.

## Source code and building

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download). The GUI builds on any system but runs only on
Windows; Visual Studio 2026 (or 2022 17.13+) opens `Hashing.slnx`.

```
dotnet test                                   # all tests
dotnet run --project src/Hashing.Cli -- --help
dotnet run --project src/Hashing.Gui          # Windows only
dotnet publish src/Hashing.Cli -c Release -r linux-x64   # native executable, no .NET needed to run it
```

Folders:

* *src/Hashing.Core*: hashing, verification and reports, shared by the CLI and the GUI
* *src/Hashing.Cli*: the `hashing-cli` command
* *src/Hashing.Gui*: the Windows app
* *tests*: automated tests
* *docs*: roadmap, review of 1.5, Windows test checklist

Hashes are computed by the operating system's cryptography through .NET (CNG on Windows, OpenSSL on Linux).
Version 2.0 has no third-party dependencies. It drops SHA-224, which 1.5 offered but .NET does not provide.

Developed by [Jerome Vonk](https://jeromevonk.github.io/).
