# hashing-app

#ashing is a free Windows application for calculating and verifying cryptographic hashes: MD5, SHA-1 and SHA-2
(SHA-224, SHA-256, SHA-384, SHA-512). Version 2.0 also comes as a command-line tool, `hashing`, for Windows,
Linux and macOS.

* App [home page](https://hashingapp.github.io/)

> **Branch `v2`** holds version 2.0, a rewrite in C# on .NET 10, in progress. Version 1.5 (C++/CLI) is still in
> `source/` and its binaries in `released/`. See [docs/ROADMAP.md](docs/ROADMAP.md).

## Command line

```
hashing ubuntu.iso                       # SHA-256, in the format of sha256sum
hashing -a md5,sha1 *.zip                # several algorithms
hashing setup.exe --verify <hash>        # compare with a published hash (any case, spaces ignored)
hashing *.iso > SHA256SUMS               # write a checksum file...
hashing -c SHA256SUMS                    # ...and check it later (sha256sum -c can read it too)
hashing --text "hello" -a md5            # hash text; --hex for bytes in hexadecimal
```

`hashing --help` lists every option. Exit codes: 0 success, 1 mismatch, 2 invalid arguments, 3 unreadable file.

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
* *src/Hashing.Cli*: the `hashing` command
* *src/Hashing.Gui*: the Windows app
* *tests*: automated tests
* *docs*: roadmap, review of 1.5, Windows test checklist
* *source*, *inc*, *lib*, *released*: version 1.5 (C++/CLI, OpenSSL 1.1.0g), kept until 2.0 is released

MD5, SHA-1 and SHA-2 are computed by the operating system's cryptography through .NET (CNG on Windows, OpenSSL on
Linux). SHA-224 uses [BouncyCastle](https://www.bouncycastle.org/csharp/), because .NET does not provide it.

Developed by [Jerome Vonk](https://jeromevonk.github.io/).
