using System.Globalization;
using System.Text;
using Hashing.Core;

namespace Hashing.Gui;

/// <summary>
/// The main window, with the same three tabs as version 1.5: Single file, Multiple files and Manual input.
/// </summary>
public partial class MainForm : Form
{
    /// <summary>The algorithms with a row of their own on the Single file tab, as in version 1.5.</summary>
    private static readonly HashAlgorithmKind[] SingleTabAlgorithms =
        [HashAlgorithmKind.Md5, HashAlgorithmKind.Sha1, HashAlgorithmKind.Sha256, HashAlgorithmKind.Sha512];

    /// <summary>Default of the "Choose hash" lists. Version 1.5 used SHA-1, which is no longer considered secure.</summary>
    private const HashAlgorithmKind DefaultAlgorithm = HashAlgorithmKind.Sha256;

    private readonly Dictionary<HashAlgorithmKind, TextBox> _singleBoxes;
    private readonly Dictionary<object, HashAlgorithmKind> _algorithmOfControl = [];
    private readonly Dictionary<HashAlgorithmKind, byte[]> _singleHashes = [];
    private readonly List<string> _tempFiles = [];

    private string? _singleFile;
    private List<string> _multipleFiles = [];
    private string _multipleReport = string.Empty;
    private CancellationTokenSource? _cancellation;
    private bool _reformattingManualInput;
    private string _lastValidManualInput = string.Empty;

    public MainForm(string[] args)
    {
        InitializeComponent();

        _singleBoxes = new()
        {
            [HashAlgorithmKind.Md5] = md5Box,
            [HashAlgorithmKind.Sha1] = sha1Box,
            [HashAlgorithmKind.Sha256] = sha256Box,
            [HashAlgorithmKind.Sha512] = sha512Box,
        };
        _algorithmOfControl[md5Button] = _algorithmOfControl[md5CopyButton] = HashAlgorithmKind.Md5;
        _algorithmOfControl[sha1Button] = _algorithmOfControl[sha1CopyButton] = HashAlgorithmKind.Sha1;
        _algorithmOfControl[sha256Button] = _algorithmOfControl[sha256CopyButton] = HashAlgorithmKind.Sha256;
        _algorithmOfControl[sha512Button] = _algorithmOfControl[sha512CopyButton] = HashAlgorithmKind.Sha512;

        ApplyLook();
        FillAlgorithmLists();
        EnableDragAndDrop();

        // Paste as plain text, so formatting copied from web pages or documents does not come along (as in 1.5).
        manualInputBox.KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                manualInputBox.Paste(DataFormats.GetFormat(DataFormats.UnicodeText));
                e.Handled = true;
            }
        };
        Text = $"#ashing {Ui.Version}";

        OpenArguments(args);
    }

    // ---------------------------------------------------------------------------------------
    // Setup
    // ---------------------------------------------------------------------------------------

    /// <summary>Images and colors, kept out of InitializeComponent so the designer stays simple.</summary>
    private void ApplyLook()
    {
        Icon = Ui.AppIcon;
        cancelButton.Image = Ui.CancelImage;

        foreach (var copyButton in new[] { md5CopyButton, sha1CopyButton, sha256CopyButton, sha512CopyButton, manualCopyButton })
        {
            copyButton.BackgroundImage = Ui.CopyImage;
            toolTip.SetToolTip(copyButton, "Copy to clipboard");
        }

        foreach (var button in new[] { md5Button, sha1Button, sha256Button, sha512Button, allButton, multipleCalculateButton, manualCalculateButton })
        {
            button.BackColor = Ui.ActionGreen;
        }

        foreach (var button in new[] { saveSingleButton, multipleCopyButton, multipleSaveButton, multipleOpenButton })
        {
            button.BackColor = Ui.OutputYellow;
        }

        toolTip.SetToolTip(allButton, "Calculate MD5, SHA-1, SHA-256 and SHA-512 reading the file only once");
        toolTip.SetToolTip(verifyButton, "Compare with a hash published by the author of the file");
    }

    private void FillAlgorithmLists()
    {
        foreach (var list in new[] { multipleAlgorithmBox, manualAlgorithmBox })
        {
            list.Items.Clear();
            foreach (var algorithm in HashAlgorithms.All)
            {
                list.Items.Add(algorithm.DisplayName());
            }

            list.SelectedIndex = HashAlgorithms.All.ToList().IndexOf(DefaultAlgorithm);
        }

        manualInputKindBox.SelectedIndex = 0;
    }

    private void EnableDragAndDrop()
    {
        foreach (Control control in new Control[] { tabSingle, tabMultiple, singlePathBox, multipleFilesBox, multipleResultsBox })
        {
            control.AllowDrop = true;
            control.DragEnter += MainForm_DragEnter;
            control.DragDrop += MainForm_DragDrop;
        }
    }

    /// <summary>
    /// Files passed on the command line (by "Send To", the right-click menu or a shortcut).
    /// Folders, shortcuts and missing files are skipped.
    /// </summary>
    private void OpenArguments(string[] args)
    {
        if (args.Length == 0)
        {
            return;
        }

        var files = UsableFiles(args, out var skipped);
        OpenFiles(files);
        if (skipped > 0)
        {
            SetStatus($"Ignored {skipped} item(s) that are folders, shortcuts or missing files");
        }
    }

    private static List<string> UsableFiles(IEnumerable<string> paths, out int skipped)
    {
        var files = new List<string>();
        skipped = 0;
        foreach (var path in paths)
        {
            if (File.Exists(path) && !path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                files.Add(Path.GetFullPath(path));
            }
            else
            {
                skipped++;
            }
        }

        return files;
    }

    /// <summary>One file goes to the Single file tab; several go to the Multiple files tab.</summary>
    private void OpenFiles(List<string> files)
    {
        if (files.Count == 1)
        {
            SetSingleFile(files[0]);
            tabControl.SelectedTab = tabSingle;
        }
        else if (files.Count > 1)
        {
            SetMultipleFiles(files);
            tabControl.SelectedTab = tabMultiple;
        }
    }

    // ---------------------------------------------------------------------------------------
    // Status bar and long operations
    // ---------------------------------------------------------------------------------------

    private void SetStatus(string text) => statusLabel.Text = text;

    private bool IsBusy => _cancellation is not null;

    /// <summary>Disables the buttons that start work and returns the token for the Cancel button.</summary>
    private CancellationToken BeginOperation()
    {
        _cancellation = new CancellationTokenSource();
        progressBar.Value = 0;
        cancelButton.Enabled = true;
        foreach (var control in new Control[]
                 {
                     singleBrowseButton, md5Button, sha1Button, sha256Button, sha512Button, allButton, verifyButton,
                     multipleBrowseButton, multipleCalculateButton,
                 })
        {
            control.Enabled = false;
        }

        return _cancellation.Token;
    }

    private void EndOperation()
    {
        _cancellation?.Dispose();
        _cancellation = null;
        cancelButton.Enabled = false;
        foreach (var control in new Control[]
                 {
                     singleBrowseButton, md5Button, sha1Button, sha256Button, sha512Button, allButton, verifyButton,
                     multipleBrowseButton, multipleCalculateButton,
                 })
        {
            control.Enabled = true;
        }
    }

    private void CancelButton_Click(object? sender, EventArgs e) => _cancellation?.Cancel();

    private static bool IsFileError(Exception ex) =>
        ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;

    // ---------------------------------------------------------------------------------------
    // Tab 1: Single file
    // ---------------------------------------------------------------------------------------

    private void SetSingleFile(string path)
    {
        _singleFile = path;
        _singleHashes.Clear();
        singlePathBox.Text = path;
        toolTip.SetToolTip(singlePathBox, path);
        foreach (var box in _singleBoxes.Values)
        {
            box.Clear();
        }

        progressBar.Value = 0;
        SetStatus(string.Empty);
    }

    private void SingleBrowseButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Select a file to hash" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            SetSingleFile(dialog.FileName);
        }
    }

    private async void HashButton_Click(object? sender, EventArgs e)
    {
        if (sender is not null && _algorithmOfControl.TryGetValue(sender, out var algorithm))
        {
            await HashSingleFileAsync([algorithm]);
        }
    }

    private async void AllButton_Click(object? sender, EventArgs e) => await HashSingleFileAsync(SingleTabAlgorithms);

    /// <summary>Hashes the selected file with the given algorithms, reading it once. Returns false if it did not finish.</summary>
    private async Task<bool> HashSingleFileAsync(IReadOnlyCollection<HashAlgorithmKind> algorithms)
    {
        if (_singleFile is null)
        {
            SetStatus("No file selected");
            return false;
        }

        if (IsBusy)
        {
            return false;
        }

        foreach (var algorithm in algorithms)
        {
            _singleHashes.Remove(algorithm);
            if (_singleBoxes.TryGetValue(algorithm, out var box))
            {
                box.Clear();
            }
        }

        SetStatus($"Calculating {string.Join(", ", algorithms.Select(a => a.DisplayName()))}...");
        var token = BeginOperation();
        try
        {
            var progress = new Progress<HashProgress>(p => progressBar.Value = p.Percent ?? 0);
            var results = await Hasher.HashFileAsync(_singleFile, algorithms, progress, token);
            foreach (var (algorithm, hash) in results)
            {
                _singleHashes[algorithm] = hash;
                if (_singleBoxes.TryGetValue(algorithm, out var box))
                {
                    box.Text = Hex.Format(hash);
                }
            }

            progressBar.Value = 100;
            SetStatus("Done");
            return true;
        }
        catch (OperationCanceledException)
        {
            progressBar.Value = 0;
            SetStatus("Cancelled");
            return false;
        }
        catch (Exception ex) when (IsFileError(ex))
        {
            progressBar.Value = 0;
            SetStatus("Could not read the file");
            Ui.Error(this, "Could not read the file", $"{_singleFile}\n\n{Ui.Describe(ex)}");
            return false;
        }
        finally
        {
            EndOperation();
        }
    }

    private void CopyButton_Click(object? sender, EventArgs e)
    {
        if (sender is not null && _algorithmOfControl.TryGetValue(sender, out var algorithm))
        {
            var text = _singleBoxes[algorithm].Text;
            SetStatus(text.Length == 0 ? string.Empty : Ui.TryCopy(text) ? "Copied!" : "Failed copying to clipboard, please try again");
        }
    }

    /// <summary>
    /// Asks for the published hash and compares it. Unlike version 1.5, the hash does not have to be calculated
    /// first: its length tells which algorithm it is, and that hash is calculated if needed.
    /// </summary>
    private async void VerifyButton_Click(object? sender, EventArgs e)
    {
        if (_singleFile is null)
        {
            SetStatus("Select a file first");
            return;
        }

        using var dialog = new VerifyDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK || !HashVerifier.TryIdentifyAlgorithm(dialog.Hash, out var algorithm))
        {
            SetStatus(string.Empty);
            return;
        }

        if (!_singleHashes.ContainsKey(algorithm) && !await HashSingleFileAsync([algorithm]))
        {
            return;
        }

        var actual = _singleHashes[algorithm];
        var fileName = Path.GetFileName(_singleFile);
        if (HashVerifier.Matches(dialog.Hash, actual))
        {
            SetStatus($"Match: {algorithm.DisplayName()}");
            Ui.Info(this, "Match!", $"The hash matches the {algorithm.DisplayName()} of {fileName}.");
        }
        else
        {
            SetStatus("No match");
            Ui.Error(
                this,
                "No match",
                $"The hash you entered does not match the {algorithm.DisplayName()} of {fileName}.\n\n" +
                $"Entered:\n{dialog.Hash}\n\nCalculated:\n{Hex.Format(actual)}\n\n" +
                "If you downloaded this file, do not open it: it may be damaged or modified.");
        }
    }

    private void SaveSingleButton_Click(object? sender, EventArgs e)
    {
        if (_singleFile is null || _singleHashes.Count == 0)
        {
            SetStatus("No data to save. Perform a hash operation");
            return;
        }

        using var dialog = new SaveFileDialog { Filter = "Text files|*.txt", FileName = Path.GetFileName(_singleFile) + ".hashes.txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var hashes = _singleHashes.ToDictionary(pair => pair.Key, pair => Hex.Format(pair.Value));
        SaveText(dialog.FileName, Reports.SingleFile(_singleFile, hashes));
    }

    private void SaveText(string path, string text)
    {
        try
        {
            File.WriteAllText(path, text, new UTF8Encoding(false));
            SetStatus("Saved");
        }
        catch (Exception ex) when (IsFileError(ex))
        {
            Ui.Error(this, "Could not save", $"{path}\n\n{Ui.Describe(ex)}");
        }
    }

    // ---------------------------------------------------------------------------------------
    // Tab 2: Multiple files
    // ---------------------------------------------------------------------------------------

    private void SetMultipleFiles(IEnumerable<string> files)
    {
        // Results are listed alphabetically, as in version 1.5.
        _multipleFiles = files.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.CurrentCultureIgnoreCase).ToList();
        multipleFilesBox.Text = _multipleFiles.Count == 1 ? "1 file selected" : $"{_multipleFiles.Count} files selected";
        multipleResultsBox.Clear();
        _multipleReport = string.Empty;
        progressBar.Value = 0;
        SetStatus(string.Empty);
    }

    private void MultipleBrowseButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Select files to hash", Multiselect = true };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            SetMultipleFiles(dialog.FileNames);
        }
    }

    private async void MultipleCalculateButton_Click(object? sender, EventArgs e)
    {
        if (_multipleFiles.Count == 0)
        {
            SetStatus("No file selected");
            return;
        }

        if (IsBusy)
        {
            return;
        }

        var algorithm = HashAlgorithms.All[multipleAlgorithmBox.SelectedIndex];
        var files = _multipleFiles;
        var entries = new List<FileHashEntry>(files.Count);
        multipleResultsBox.Clear();
        var token = BeginOperation();
        try
        {
            for (var i = 0; i < files.Count; i++)
            {
                var file = files[i];
                var index = i;
                SetStatus($"Hashing file {i + 1} of {files.Count}");
                var progress = new Progress<HashProgress>(p =>
                    progressBar.Value = (int)Math.Min(100, ((index * 100L) + (p.Percent ?? 0)) / files.Count));
                try
                {
                    var hash = await Hasher.HashFileAsync(file, algorithm, progress, token);
                    entries.Add(FileHashEntry.WithFileDetails(file, Hex.Format(hash), null, FileHashEntry.ReadFileVersion(file)));
                }
                catch (Exception ex) when (IsFileError(ex))
                {
                    entries.Add(new FileHashEntry(file, null, Ui.Describe(ex)));
                }
            }

            _multipleReport = Reports.MultipleFiles(entries, algorithm, "\r\n", CultureInfo.CurrentCulture);
            multipleResultsBox.Text = _multipleReport.Replace("\r\n", "\n", StringComparison.Ordinal);
            progressBar.Value = 100;
            var failed = entries.Count(entry => !entry.Succeeded);
            SetStatus(failed switch
            {
                0 => "Done",
                1 => "Done - unable to hash 1 file",
                _ => $"Done - unable to hash {failed} files",
            });
        }
        catch (OperationCanceledException)
        {
            progressBar.Value = 0;
            SetStatus("Cancelled");
        }
        finally
        {
            EndOperation();
        }
    }

    private void MultipleCopyButton_Click(object? sender, EventArgs e)
    {
        if (_multipleReport.Length > 0)
        {
            SetStatus(Ui.TryCopy(_multipleReport) ? "Copied!" : "Failed copying to clipboard, please try again");
        }
    }

    private void MultipleSaveButton_Click(object? sender, EventArgs e)
    {
        if (_multipleReport.Length == 0)
        {
            SetStatus("No data to save. Calculate the hashes first");
            return;
        }

        using var dialog = new SaveFileDialog { Filter = "Text files|*.txt", FileName = "hashes.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            SaveText(dialog.FileName, Reports.WithGeneratedHeader(_multipleReport, DateTime.Now, "\r\n", CultureInfo.CurrentCulture));
        }
        else
        {
            SetStatus("Cancelled");
        }
    }

    /// <summary>Writes the results to a temporary .txt file and opens it with the default text editor.</summary>
    private void MultipleOpenButton_Click(object? sender, EventArgs e)
    {
        if (_multipleReport.Length == 0)
        {
            return;
        }

        var path = Path.Combine(Path.GetTempPath(), $"hashing-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
        try
        {
            File.WriteAllText(path, Reports.WithGeneratedHeader(_multipleReport, DateTime.Now, "\r\n", CultureInfo.CurrentCulture), new UTF8Encoding(false));
            _tempFiles.Add(path);
            Ui.Open(path);
        }
        catch (Exception ex) when (IsFileError(ex))
        {
            SetStatus(Ui.Describe(ex));
        }
    }

    // ---------------------------------------------------------------------------------------
    // Tab 3: Manual input
    // ---------------------------------------------------------------------------------------

    private bool ManualInputIsHex => manualInputKindBox.SelectedIndex == 0;

    /// <summary>In hexadecimal mode, only hex digits, spaces and control keys (backspace, Ctrl+V...) are accepted.</summary>
    private void ManualInputBox_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (ManualInputIsHex && !char.IsControl(e.KeyChar) && !char.IsAsciiHexDigit(e.KeyChar) && e.KeyChar != ' ')
        {
            e.Handled = true;
        }
    }

    private void ManualInputBox_TextChanged(object? sender, EventArgs e)
    {
        if (_reformattingManualInput)
        {
            return;
        }

        if (ManualInputIsHex)
        {
            ReformatHexInput();
        }

        UpdateManualResult(automatic: true);
    }

    /// <summary>
    /// Shows hex input as byte pairs ("AA BB CC") while keeping the cursor after the same digit.
    /// Pasted text with anything other than hex digits and whitespace is rejected, as in version 1.5.
    /// </summary>
    private void ReformatHexInput()
    {
        var text = manualInputBox.Text;
        if (text.Any(c => !char.IsAsciiHexDigit(c) && !char.IsWhiteSpace(c)))
        {
            SetManualInput(_lastValidManualInput, _lastValidManualInput.Length);
            SetStatus("The input can only contain hexadecimal digits: 0-9, a-f, A-F");
            return;
        }

        var caret = manualInputBox.SelectionStart;
        var digitsBeforeCaret = text[..Math.Min(caret, text.Length)].Count(char.IsAsciiHexDigit);
        var formatted = Hex.GroupBytes(text);
        var newCaret = digitsBeforeCaret == 0 ? 0 : digitsBeforeCaret + ((digitsBeforeCaret - 1) / 2);
        if (formatted != text)
        {
            SetManualInput(formatted, newCaret);
        }

        _lastValidManualInput = formatted;
    }

    private void SetManualInput(string text, int caret)
    {
        _reformattingManualInput = true;
        try
        {
            manualInputBox.Text = text;
            manualInputBox.SelectionStart = Math.Min(caret, text.Length);
        }
        finally
        {
            _reformattingManualInput = false;
        }
    }

    private void ManualInputKindBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        manualInstructionLabel.Text = ManualInputIsHex
            ? "Input bytes in hexadecimal (2 characters per byte):"
            : "Input text (it is hashed as UTF-8 bytes):";
        _lastValidManualInput = string.Empty;
        SetManualInput(string.Empty, 0);
        UpdateManualResult(automatic: true);
    }

    private void ManualSettings_Changed(object? sender, EventArgs e) => UpdateManualResult(automatic: true);

    private void ManualCalculateButton_Click(object? sender, EventArgs e) => UpdateManualResult(automatic: false);

    /// <summary>
    /// Updates the byte count and, when calculating automatically or on request, the result.
    /// An odd number of hex digits is not hashed: version 1.5 silently dropped the last digit.
    /// </summary>
    private void UpdateManualResult(bool automatic)
    {
        if (manualAlgorithmBox.SelectedIndex < 0 || manualInputKindBox.SelectedIndex < 0)
        {
            return;
        }

        byte[]? data;
        if (ManualInputIsHex)
        {
            var digits = Hex.RemoveWhitespace(manualInputBox.Text);
            var complete = digits.Length % 2 == 0;
            manualBytesLabel.Text = complete ? Bytes(digits.Length / 2) : Bytes(digits.Length / 2) + " + 1 digit";
            manualBytesLabel.ForeColor = complete ? CounterGreen : Color.Firebrick;
            data = Hex.TryParse(digits, out var bytes) ? bytes : null;
        }
        else
        {
            data = Encoding.UTF8.GetBytes(manualInputBox.Text);
            manualBytesLabel.Text = Bytes(data.Length);
            manualBytesLabel.ForeColor = CounterGreen;
        }

        if (automatic && !manualAutoCheck.Checked)
        {
            return;
        }

        if (data is null)
        {
            manualResultBox.Clear();
            if (!automatic)
            {
                Ui.Error(this, "Invalid input", "Enter two hexadecimal digits (0-9, a-f) for each byte.");
            }

            return;
        }

        if (data.Length == 0)
        {
            manualResultBox.Clear();
            SetStatus(string.Empty);
            return;
        }

        var algorithm = HashAlgorithms.All[manualAlgorithmBox.SelectedIndex];
        manualResultBox.Text = Hex.Format(Hasher.Hash(algorithm, data));
        SetStatus("Done");
    }

    private static readonly Color CounterGreen = Color.FromArgb(0, 160, 0);

    private static string Bytes(int count) => count == 1 ? "1 byte" : $"{count} bytes";

    private void ManualCopyButton_Click(object? sender, EventArgs e)
    {
        if (manualResultBox.TextLength > 0)
        {
            SetStatus(Ui.TryCopy(manualResultBox.Text) ? "Copied!" : "Failed copying to clipboard, please try again");
        }
    }

    // ---------------------------------------------------------------------------------------
    // Drag and drop
    // ---------------------------------------------------------------------------------------

    private void MainForm_DragEnter(object? sender, DragEventArgs e)
    {
        var accept = !IsBusy
            && e.Data?.GetData(DataFormats.FileDrop) is string[] paths
            && UsableFiles(paths, out _).Count > 0;
        e.Effect = accept ? DragDropEffects.Link : DragDropEffects.None;
    }

    private void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (IsBusy || e.Data?.GetData(DataFormats.FileDrop) is not string[] paths)
        {
            return;
        }

        var files = UsableFiles(paths, out var skipped);
        OpenFiles(files);
        if (skipped > 0)
        {
            SetStatus($"Ignored {skipped} item(s) that are folders or shortcuts");
        }
    }

    // ---------------------------------------------------------------------------------------
    // Menus
    // ---------------------------------------------------------------------------------------

    private void OptionsMenu_DropDownOpening(object? sender, EventArgs e)
    {
        contextMenuMenuItem.Checked = ShellIntegration.IsContextMenuInstalled();
        sendToMenuItem.Checked = ShellIntegration.IsSendToInstalled();
    }

    private void ContextMenuMenuItem_Click(object? sender, EventArgs e) =>
        ToggleIntegration(ShellIntegration.IsContextMenuInstalled(), ShellIntegration.InstallContextMenu, ShellIntegration.UninstallContextMenu,
            "\"Hash with #ashing\" was added to the right-click menu of files.\n\nOn Windows 11 it is under \"Show more options\".",
            "\"Hash with #ashing\" was removed from the right-click menu.");

    private void SendToMenuItem_Click(object? sender, EventArgs e) =>
        ToggleIntegration(ShellIntegration.IsSendToInstalled(), ShellIntegration.InstallSendTo, ShellIntegration.UninstallSendTo,
            "#ashing was added to the \"Send to\" menu.\n\nSelect one or more files, right-click and choose Send to > #ashing.",
            "#ashing was removed from the \"Send to\" menu.");

    private void ToggleIntegration(bool installed, Action install, Action uninstall, string installedMessage, string removedMessage)
    {
        try
        {
            if (installed)
            {
                uninstall();
                SetStatus(removedMessage.Split('\n')[0]);
            }
            else
            {
                install();
                Ui.Info(this, "#ashing", installedMessage);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException
                                       or System.Runtime.InteropServices.COMException)
        {
            Ui.Error(this, "#ashing", $"That did not work:\n\n{ex.Message}");
        }
    }

    private void AboutMenuItem_Click(object? sender, EventArgs e)
    {
        using var dialog = new AboutDialog();
        dialog.ShowDialog(this);
    }

    private void WebsiteMenuItem_Click(object? sender, EventArgs e) => Ui.Open(Ui.Website);

    private void DonateMenuItem_Click(object? sender, EventArgs e) => Ui.Open(Ui.DonatePage);

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _cancellation?.Cancel();
        foreach (var file in _tempFiles)
        {
            try
            {
                File.Delete(file);
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                // The editor may still have it open; Windows cleans the temp folder eventually.
            }
        }
    }
}
