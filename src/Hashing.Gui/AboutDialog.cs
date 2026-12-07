namespace Hashing.Gui;

/// <summary>Version and license information.</summary>
internal sealed class AboutDialog : Form
{
    public AboutDialog()
    {
        Text = "About";
        Icon = Ui.AppIcon;
        BackColor = Color.White;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 280);

        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Calibri", 11F, FontStyle.Bold),
            Text = $"#ashing | Version {Ui.Version}",
            Margin = new Padding(3, 3, 3, 9),
        };

        var text = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Calibri", 9.75F),
            DetectUrls = true,
            Text =
                "Copyright (c) 2015-2026 Jerome Vergueiro Vonk.\n" +
                "Web: https://hashingapp.github.io/\n" +
                "Source code: https://github.com/jeromevonk/hashing-app\n\n" +
                "This program is free software, released under the MIT License. " +
                "It is provided \"as is\", without warranty of any kind, express or implied.\n\n" +
                "MD5, SHA-1 and SHA-2 are calculated by the cryptography of your operating system through .NET. " +
                "SHA-224 uses the BouncyCastle library (MIT License).",
        };
        text.LinkClicked += (_, e) =>
        {
            if (e.LinkText is { } link)
            {
                Ui.Open(link);
            }
        };

        var okButton = new Button
        {
            Text = "OK",
            FlatStyle = FlatStyle.Popup,
            BackColor = Color.FromArgb(128, 255, 128),
            Size = new Size(80, 28),
            Anchor = AnchorStyles.None,
            DialogResult = DialogResult.OK,
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(text, 0, 1);
        layout.Controls.Add(okButton, 0, 2);
        Controls.Add(layout);

        AcceptButton = okButton;
        CancelButton = okButton;
    }
}
