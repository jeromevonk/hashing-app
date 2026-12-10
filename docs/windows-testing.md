# Testing on Windows

Two parts: recording what version 1.5 does (phase 1), then checking the new 2.0 app (phases 5 and 6).
Run everything in PowerShell from an empty folder, for example `C:\hashing-test`.

## Part 1: baseline with version 1.5

### 1. Create the test files

```powershell
mkdir C:\hashing-test; cd C:\hashing-test
[IO.File]::WriteAllBytes("$PWD\empty.bin", [byte[]]@())
[IO.File]::WriteAllText("$PWD\abc.txt", "abc")
[IO.File]::WriteAllText("$PWD\ação 文件.txt", "x")
# 5 GiB of zeros (above 4 GiB on purpose). Needs 5 GB of free space; delete it afterwards.
$f = [IO.File]::Create("$PWD\zeros-5GiB.bin"); $f.SetLength(5GB); $f.Close()
```

### 2. Hash them with 1.5

Use `Hashing.exe` from `Hashing_1_5.zip` in the [1.5 release](https://github.com/jeromevonk/hashing-app/releases/tag/v1.5).

1. **Multiple files** tab: select the four files, choose **MD5**, Calculate, **Save as text file** as
   `v1.5-md5.txt`. Repeat with **SHA-256** (`v1.5-sha256.txt`).
2. **Single file** tab with `zeros-5GiB.bin`: time **MD5** and then **SHA-256** with a stopwatch.
   This checks the hypothesis that 1.5 is much slower for SHA than for MD5 (see [v1.5-review.md](v1.5-review.md), item 2).
3. Note anything odd (for example an error on `ação 文件.txt`).

### 3. Expected values

Computed on Linux with coreutils. Every hash from 1.5 and 2.0 must match these.

| File | MD5 | SHA-256 |
|------|-----|---------|
| empty.bin | `D41D8CD98F00B204E9800998ECF8427E` | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| abc.txt | `900150983CD24FB0D6963F7D28E17F72` | `BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD` |
| ação 文件.txt | `9DD4E461268C8034F5C8564E155C67A6` | `2D711642B726B04401627CA9FBAC32F5C8530FB1903CC4DB02258717921A4881` |
| zeros-5GiB.bin | `EC4BCC8776EA04479B786E063A9ACE45` | `7F06C62352AEBD8125B2A1841E2B9E1FFCBED602F381C3DCB3200200E383D1D5` |

SHA-1 and SHA-512, if you want to check those buttons too:

| File | SHA-1 | SHA-512 |
|------|-------|---------|
| empty.bin | `DA39A3EE5E6B4B0D3255BFEF95601890AFD80709` | `CF83E1357EEFB8BDF1542850D66D8007D620E4050B5715DC83F4A921D36CE9CE47D0D13C5D85F2B0FF8318D2877EEC2F63B931BD47417A81A538327AF927DA3E` |
| abc.txt | `A9993E364706816ABA3E25717850C26C9CD0D89D` | `DDAF35A193617ABACC417349AE20413112E6FA4E89A97EA20A9EEEE64B55D39A2192992A274FC1A836BA3C23A3FEEBBD454D4423643CE80E2A9AC94FA54CA49F` |
| ação 文件.txt | `11F6AD8EC52A2984ABAAFD7C3B516503785C2072` | `A4ABD4448C49562D828115D13A1FCCEA927F52B4D5459297F8B43E42DA89238BC13626E43DCB38DDB082488927EC904FB42057443983E88585179D50551AFE62` |
| zeros-5GiB.bin | `13EDCCC7871C2016FBE8A2A0D808E19A90FBFC63` | `E4F21997407B9CB0DF347F6EBA2FEAEB14C19F15CF784DA06B78E1D5FF776A419535C894DEA10A859FA72BCB234E94ADA0FC86DE0FF127BF9280EEDE8D473EDB` |

## Part 2: build and test 2.0

### Build

Install **Visual Studio 2026** (or 2022 17.13+) Community with the **.NET desktop development** workload, which
includes the .NET 10 SDK. Then either open `Hashing.slnx` and press F5 with **Hashing.Gui** as the startup project,
or from PowerShell in the repository:

```powershell
git switch v2
dotnet test
dotnet run --project src\Hashing.Gui
```

Alternative without building: after the branch is pushed, the CI run of each commit has the packaged apps as
artifacts (`Hashing-windows-x64`, `Hashing-windows-x64-requires-dotnet10`, `hashing-cli-windows-x64`).

If the Windows Forms designer cannot open `MainForm.cs`, say so: the layout code was written by hand in designer
style, without the designer, and may need a small adjustment.

### Checklist

Command line (`dotnet run --project src\Hashing.Cli -- <arguments>`, or the `hashing-cli.exe` from CI):

- [ ] `hashing-cli --all (Get-ChildItem C:\hashing-test -File).FullName` — hashes match the tables above
      (PowerShell does not expand `*` for programs, hence `Get-ChildItem`)
- [ ] `hashing-cli C:\hashing-test\abc.txt --verify BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD` prints OK
- [ ] Progress is shown for `zeros-5GiB.bin` and Ctrl+C stops it

GUI — Single file:

- [ ] Window opens centered, icon and title `#ashing 2.0.0`, text is sharp at 125%/150% display scaling
- [ ] **Resize and maximize**: hash boxes, path box and buttons follow the window; nothing overlaps at the minimum size
- [ ] Browse File, and drag and drop of one file onto the window
- [ ] Each algorithm button gives the expected hash; **Calculate all four** fills the four boxes
- [ ] Progress bar moves and **Cancel** stops hashing `zeros-5GiB.bin`
- [ ] Copy buttons put the hash on the clipboard ("Copied!")
- [ ] **Verify**: copy a SHA-256 from the table first; the dialog pastes it automatically and says "SHA-256"
- [ ] Verify with a hash that was not calculated yet (it is calculated automatically); with a wrong hash (error message)
- [ ] Save all to text file: same layout as 1.5
- [ ] `ação 文件.txt` works (1.5 may fail on it)
- [ ] A file open in another program (for example an open Excel file) can still be hashed, or shows a clear message

GUI — Multiple files:

- [ ] Browse Files with several files; drag and drop of several files switches to this tab
- [ ] Each algorithm in the list; results sorted by name; `.exe`/`.dll` files show a Version line
- [ ] Copy to clipboard, Save as text file (with "Generated at"), Open in text editor
- [ ] Dropping a folder together with files: the folder is ignored and the status bar says so

GUI — Manual input:

- [ ] Typing hex formats it as `AA BB CC`; letters other than a-f are refused; pasting text with other characters is refused
- [ ] Typing `616263` with SHA-256 gives `BA7816BF...`; an odd number of digits shows "+ 1 digit" and no result
- [ ] Input "Text (UTF-8)", typing `abc` gives the same `BA7816BF...`
- [ ] Turning off Automatic calculation and using the Calculate button

GUI — Options menu (Explorer integration):

- [ ] Add the right-click entry; right-click a file in Explorer (Windows 11: "Show more options") > **Hash with #ashing**
      opens the app with that file
- [ ] The menu shows the entry as checked; clicking again removes it
- [ ] Add to "Send to"; select several files > Send to > **#ashing** opens Multiple files with all of them
- [ ] Remove it again

Other:

- [ ] Help > About (F12), Website (F10), Donate open the right pages
- [ ] Closing while hashing does not hang
