using Hashing.Core;

namespace Hashing.Gui;

/// <summary>
/// Asks for the hash to compare with. As in version 1.4+, a hash on the clipboard is pasted automatically.
/// Spaces, line breaks and letter case do not matter; the algorithm is recognized from the length.
/// </summary>
internal sealed class VerifyDialog : Form
{
    private readonly TextBox _hashBox = new();
    private readonly Label _infoLabel = new();
    private readonly Label _pastedLabel = new();
    private readonly Button _verifyButton = new();

    public VerifyDialog()
    {
        Text = "Verify";
        Icon = Ui.AppIcon;
        BackColor = Color.White;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 150);
        MinimumSize = new Size(420, 190);

        var instruction = new Label
        {
            AutoSize = true,
            Text = "Paste or type the hash published for this file (MD5, SHA-1 or SHA-2):",
            Margin = new Padding(3, 3, 3, 6),
        };

        _hashBox.Font = new Font("Consolas", 9.75F);
        _hashBox.Dock = DockStyle.Fill;
        _hashBox.TextChanged += (_, _) => UpdateState();

        var pasteButton = new Button
        {
            BackgroundImage = Ui.PasteImage,
            BackgroundImageLayout = ImageLayout.Stretch,
            BackColor = Color.White,
            Size = new Size(24, 24),
            Anchor = AnchorStyles.None,
        };
        pasteButton.Click += (_, _) =>
        {
            var text = Ui.ClipboardText();
            if (text is not null)
            {
                _hashBox.Text = text.Trim();
            }
        };
        new ToolTip().SetToolTip(pasteButton, "Paste from the clipboard");

        _infoLabel.AutoSize = true;
        _infoLabel.Font = new Font("Consolas", 9F, FontStyle.Bold);
        _infoLabel.ForeColor = Color.FromArgb(0, 160, 0);

        _pastedLabel.AutoSize = true;
        _pastedLabel.ForeColor = Color.DimGray;

        _verifyButton.Text = "Verify";
        _verifyButton.FlatStyle = FlatStyle.Popup;
        _verifyButton.BackColor = Ui.ActionGreen;
        _verifyButton.Size = new Size(80, 27);
        _verifyButton.DialogResult = DialogResult.OK;

        var cancelButton = new Button
        {
            Text = "Cancel",
            FlatStyle = FlatStyle.Popup,
            Size = new Size(80, 27),
            DialogResult = DialogResult.Cancel,
        };

        var buttons = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Right, WrapContents = false };
        buttons.Controls.Add(_verifyButton);
        buttons.Controls.Add(cancelButton);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(9), ColumnCount = 2, RowCount = 5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(instruction, 0, 0);
        layout.SetColumnSpan(instruction, 2);
        layout.Controls.Add(_hashBox, 0, 1);
        layout.Controls.Add(pasteButton, 1, 1);
        layout.Controls.Add(_infoLabel, 0, 2);
        layout.Controls.Add(_pastedLabel, 0, 3);
        layout.Controls.Add(buttons, 0, 4);
        layout.SetColumnSpan(buttons, 2);
        Controls.Add(layout);

        AcceptButton = _verifyButton;
        CancelButton = cancelButton;

        PasteFromClipboardIfItLooksLikeAHash();
        UpdateState();
    }

    /// <summary>The hash entered, in upper case without spaces. Valid once the dialog returns OK.</summary>
    public string Hash { get; private set; } = string.Empty;

    private void PasteFromClipboardIfItLooksLikeAHash()
    {
        var text = Ui.ClipboardText()?.Trim();
        if (text is not null && text.Length <= 400 && HashVerifier.TryIdentifyAlgorithm(text, out _))
        {
            _hashBox.Text = text;
            _pastedLabel.Text = "Text automatically pasted from the clipboard!";
        }
    }

    private void UpdateState()
    {
        if (HashVerifier.TryIdentifyAlgorithm(_hashBox.Text, out var algorithm) && HashVerifier.TryNormalize(_hashBox.Text, out var normalized))
        {
            Hash = normalized;
            _infoLabel.ForeColor = Color.FromArgb(0, 160, 0);
            _infoLabel.Text = $"{algorithm.DisplayName()} ({algorithm.DigestSize()} bytes)";
            _verifyButton.Enabled = true;
            return;
        }

        Hash = string.Empty;
        _verifyButton.Enabled = false;
        var digits = Hex.RemoveWhitespace(_hashBox.Text);
        _infoLabel.ForeColor = Color.Firebrick;
        _infoLabel.Text = digits.Length == 0
            ? string.Empty
            : digits.All(char.IsAsciiHexDigit)
                ? $"{digits.Length} hex digits: not the length of an MD5, SHA-1 or SHA-2 hash"
                : "Only hexadecimal digits (0-9, a-f) are allowed";
    }
}
