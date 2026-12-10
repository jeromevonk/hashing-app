# Roadmap to Hashing 2.0

Version 1.5 (C++/CLI, .NET Framework 4.5.2, OpenSSL 1.1.0g) works well but is Windows-only, depends on an
OpenSSL release that has been out of support since 2019, and keeps almost all its code in one 2,700-line file.
Version 2.0 is a rewrite in C# on .NET 10 (LTS) with a shared core, a cross-platform command-line tool and a new
Windows GUI. Version 1.5 stays downloadable until 2.0 is released.

## Phases

| # | Phase | Where | Status |
|---|-------|-------|--------|
| 0 | Housekeeping: fix README typos, tag `v1.5`, GitHub Release with the 1.5 binaries | Linux | Done: [release v1.5](https://github.com/jeromevonk/hashing-app/releases/tag/v1.5) |
| 1 | Safety net: hash a fixed set of files with 1.5 and record the results | Windows | **To do** — see [windows-testing.md](windows-testing.md) |
| 2 | `Hashing.Core` library + tests (NIST / RFC 1321 vectors) | Linux | Done |
| 3 | `hashing-cli` command-line tool (Windows, Linux, macOS) + tests | Linux | Done |
| 4 | CI on GitHub Actions: tests on 3 systems, packages for every platform | Linux | Done |
| 5 | New WinForms GUI with the 1.5 features, resizable window | Linux writes, Windows tests | Tested on Windows; Manual-tab byte counter moved after the test |
| 6 | Explorer integration: right-click entry and "Send to" shortcut | Windows | Written (Options menu); **needs testing on Windows** |
| 7 | Release 2.0: tag, draft release with checksums, update the website, reply on the site | Linux | To do |

Later, if wanted: a cross-platform GUI (Avalonia), winget/Scoop packages, code signing so SmartScreen does not warn.

## How we know it works

1. **Automated tests** (`dotnet test`) on Linux, Windows and macOS on every push: known-answer vectors for every
   algorithm, multi-block and multi-algorithm hashing, Unicode file names, files in use, cancellation, report
   formats, checksum-file parsing and the whole command-line interface.
2. **Comparison with 1.5**: 2.0 must give the same hashes as 1.5 for the files in phase 1. The expected values are
   already in [windows-testing.md](windows-testing.md) (computed on Linux with coreutils), so a difference also
   tells whether 1.5 itself had a bug.
3. **Cross-check with coreutils**: the CLI was compared with `md5sum`, `sha1sum`, `sha256sum`, `sha384sum` and
   `sha512sum` on empty, small, 50 MB random and Unicode-named files: all identical. It also
   reproduces the MD5 and SHA-1 of the 1.5 `Hashing.exe` published on the website.
4. **Manual checklist for the GUI** on Windows: [windows-testing.md](windows-testing.md).

## Layout of the repository (branch `v2`)

```
Hashing.slnx                 solution (Visual Studio 2022 17.13+ / 2026, or dotnet CLI)
src/Hashing.Core/            hashing, verification, reports, checksum lines (no UI)
src/Hashing.Cli/             the `hashing-cli` command
src/Hashing.Gui/             the Windows app (Hashing.exe)
tests/                       xUnit tests for Core and CLI
.github/workflows/           CI, packaging and draft releases
source/ inc/ lib/ released/  version 1.5, untouched; to be removed from main after 2.0 ships
```

## Decisions taken (easy to revisit)

- **C# / .NET 10** instead of updating C++/CLI: the only way to also run on Linux.
- **SHA-224 dropped.** .NET does not provide it; the BouncyCastle library did, but made up about 90% of the
  GUI download (5.5 MB versus 0.57 MB without it) and ran SHA-224 at ~140 MB/s versus 0.7–1.5 GB/s for the
  others. SHA-224 is rarely used for published checksums. No third-party dependencies remain.
- **Default algorithm SHA-256** in the lists (1.5 defaulted to SHA-1, which is broken for security use).
- **Message boxes** are the standard Windows ones instead of the custom green/red boxes of 1.5.
- **Same report layouts as 1.5**, so old saved reports and new ones look alike.
- **Copyright** "2015-2026 Jerome Vergueiro Vonk" (the "Diebold Inc. 2015" line in the 1.5 `AssemblyInfo.cpp`
  was a leftover; the app was written by Jerome in his own time).
- **Command name `hashing-cli`**, GUI `Hashing.exe`. The command was first `hashing`, which differed from the
  GUI only in case (and clashed with it in one Windows folder); renamed before 2.0 was published.

## Releasing

Pushing a tag `vX.Y.Z` runs `.github/workflows/release.yml`: it builds every package, zips them and creates a
**draft** release, which is published by hand after a look. The text comes from
`docs/release-notes/vX.Y.Z.md` when that file exists. Asset names carry no version, so these links always
point at the newest published release:

| Asset | Contents |
|-------|----------|
| `Hashing-windows-x64.zip` | GUI, self-contained (~50 MB, nothing to install) — the default download |
| `Hashing-windows-x64-requires-dotnet10.zip` | GUI, framework-dependent (0.6 MB, needs the .NET 10 Desktop Runtime) |
| `hashing-cli-windows-x64.zip`, `hashing-cli-linux-x64.zip`, `hashing-cli-linux-arm64.zip` | CLI, native |
| `hashing-cli-macos-arm64.zip` | CLI for Apple silicon; optional, a failed macOS build does not block the release |
| `SHA256SUMS.txt`, `SHA256SUMS-executables.txt` | SHA-256 of the zips and of the executables inside |

Link format: `https://github.com/jeromevonk/hashing-app/releases/latest/download/Hashing-windows-x64.zip`

## Open questions for Jerome

1. A GUI for Linux (Avalonia) — postponed; the CLI covers Linux for now.
2. Right-click entry: Explorer starts one app window per selected file. "Send to" handles many files in one
   window. A single-instance app (later windows hand their files to the first) would fix the right-click case;
   it is more work, so it is not done yet.
