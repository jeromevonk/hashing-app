namespace Hashing.Gui;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _cancellation?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Layout of the main window. Every area sits in a TableLayoutPanel, so the window can be resized and
    /// maximized and the hash boxes and result areas grow with it.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        optionsMenu = new ToolStripMenuItem();
        contextMenuMenuItem = new ToolStripMenuItem();
        sendToMenuItem = new ToolStripMenuItem();
        helpMenu = new ToolStripMenuItem();
        aboutMenuItem = new ToolStripMenuItem();
        websiteMenuItem = new ToolStripMenuItem();
        donateMenuItem = new ToolStripMenuItem();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        cancelButton = new ToolStripButton();
        progressBar = new ToolStripProgressBar();
        tabControl = new TabControl();
        tabSingle = new TabPage();
        singleLayout = new TableLayoutPanel();
        singleBrowseButton = new Button();
        singlePathBox = new TextBox();
        md5Button = new Button();
        md5Box = new TextBox();
        md5CopyButton = new Button();
        sha1Button = new Button();
        sha1Box = new TextBox();
        sha1CopyButton = new Button();
        sha256Button = new Button();
        sha256Box = new TextBox();
        sha256CopyButton = new Button();
        sha512Button = new Button();
        sha512Box = new TextBox();
        sha512CopyButton = new Button();
        verifyButton = new Button();
        singleBottomPanel = new FlowLayoutPanel();
        allButton = new Button();
        saveSingleButton = new Button();
        tabMultiple = new TabPage();
        multipleLayout = new TableLayoutPanel();
        multipleBrowseButton = new Button();
        multipleFilesBox = new TextBox();
        multipleOptionsPanel = new FlowLayoutPanel();
        multipleChooseLabel = new Label();
        multipleAlgorithmBox = new ComboBox();
        multipleCalculateButton = new Button();
        multipleResultsBox = new RichTextBox();
        multipleActionsPanel = new FlowLayoutPanel();
        multipleCopyButton = new Button();
        multipleSaveButton = new Button();
        multipleOpenButton = new Button();
        tabManual = new TabPage();
        manualLayout = new TableLayoutPanel();
        manualInstructionLabel = new Label();
        manualInputBox = new RichTextBox();
        manualOptionsPanel = new FlowLayoutPanel();
        manualAutoCheck = new CheckBox();
        manualInputKindLabel = new Label();
        manualInputKindBox = new ComboBox();
        manualChooseLabel = new Label();
        manualAlgorithmBox = new ComboBox();
        manualBytesLabel = new Label();
        manualCalculateButton = new Button();
        manualResultLabel = new Label();
        manualResultBox = new TextBox();
        manualCopyButton = new Button();
        toolTip = new ToolTip(components);
        menuStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        tabControl.SuspendLayout();
        tabSingle.SuspendLayout();
        singleLayout.SuspendLayout();
        singleBottomPanel.SuspendLayout();
        tabMultiple.SuspendLayout();
        multipleLayout.SuspendLayout();
        multipleOptionsPanel.SuspendLayout();
        multipleActionsPanel.SuspendLayout();
        tabManual.SuspendLayout();
        manualLayout.SuspendLayout();
        manualOptionsPanel.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.Items.AddRange(new ToolStripItem[] { optionsMenu, helpMenu });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(640, 24);
        menuStrip.TabIndex = 0;
        //
        // optionsMenu
        //
        optionsMenu.DropDownItems.AddRange(new ToolStripItem[] { contextMenuMenuItem, sendToMenuItem });
        optionsMenu.Name = "optionsMenu";
        optionsMenu.Text = "&Options";
        optionsMenu.DropDownOpening += OptionsMenu_DropDownOpening;
        //
        // contextMenuMenuItem
        //
        contextMenuMenuItem.Name = "contextMenuMenuItem";
        contextMenuMenuItem.Text = "Add \"Hash with #ashing\" to the &right-click menu of files";
        contextMenuMenuItem.Click += ContextMenuMenuItem_Click;
        //
        // sendToMenuItem
        //
        sendToMenuItem.Name = "sendToMenuItem";
        sendToMenuItem.Text = "Add #ashing to the \"&Send to\" menu (works with several files)";
        sendToMenuItem.Click += SendToMenuItem_Click;
        //
        // helpMenu
        //
        helpMenu.DropDownItems.AddRange(new ToolStripItem[] { aboutMenuItem, websiteMenuItem, donateMenuItem });
        helpMenu.Name = "helpMenu";
        helpMenu.Text = "&Help";
        //
        // aboutMenuItem
        //
        aboutMenuItem.Name = "aboutMenuItem";
        aboutMenuItem.ShortcutKeys = Keys.F12;
        aboutMenuItem.Text = "&About";
        aboutMenuItem.Click += AboutMenuItem_Click;
        //
        // websiteMenuItem
        //
        websiteMenuItem.Name = "websiteMenuItem";
        websiteMenuItem.ShortcutKeys = Keys.F10;
        websiteMenuItem.Text = "&Website";
        websiteMenuItem.Click += WebsiteMenuItem_Click;
        //
        // donateMenuItem
        //
        donateMenuItem.Name = "donateMenuItem";
        donateMenuItem.Text = "&Donate";
        donateMenuItem.Click += DonateMenuItem_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, cancelButton, progressBar });
        statusStrip.Location = new Point(0, 378);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(640, 22);
        statusStrip.TabIndex = 2;
        //
        // statusLabel
        //
        statusLabel.Name = "statusLabel";
        statusLabel.Spring = true;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cancelButton
        //
        cancelButton.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
        cancelButton.Enabled = false;
        cancelButton.Name = "cancelButton";
        cancelButton.Text = "Cancel";
        cancelButton.ToolTipText = "Stop the current operation";
        cancelButton.Click += CancelButton_Click;
        //
        // progressBar
        //
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(200, 16);
        progressBar.Style = ProgressBarStyle.Continuous;
        //
        // tabControl
        //
        tabControl.Controls.Add(tabSingle);
        tabControl.Controls.Add(tabMultiple);
        tabControl.Controls.Add(tabManual);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 24);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(640, 354);
        tabControl.TabIndex = 1;
        //
        // tabSingle
        //
        tabSingle.Controls.Add(singleLayout);
        tabSingle.Name = "tabSingle";
        tabSingle.Padding = new Padding(3);
        tabSingle.Text = "Single file";
        tabSingle.UseVisualStyleBackColor = true;
        //
        // singleLayout: [algorithm button | hash box (grows) | copy button]
        //
        singleLayout.ColumnCount = 3;
        singleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
        singleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        singleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
        singleLayout.Controls.Add(singleBrowseButton, 0, 0);
        singleLayout.Controls.Add(singlePathBox, 0, 1);
        singleLayout.Controls.Add(md5Button, 0, 2);
        singleLayout.Controls.Add(md5Box, 1, 2);
        singleLayout.Controls.Add(md5CopyButton, 2, 2);
        singleLayout.Controls.Add(sha1Button, 0, 3);
        singleLayout.Controls.Add(sha1Box, 1, 3);
        singleLayout.Controls.Add(sha1CopyButton, 2, 3);
        singleLayout.Controls.Add(sha256Button, 0, 4);
        singleLayout.Controls.Add(sha256Box, 1, 4);
        singleLayout.Controls.Add(sha256CopyButton, 2, 4);
        singleLayout.Controls.Add(sha512Button, 0, 5);
        singleLayout.Controls.Add(sha512Box, 1, 5);
        singleLayout.Controls.Add(sha512CopyButton, 2, 5);
        singleLayout.Controls.Add(verifyButton, 0, 7);
        singleLayout.Controls.Add(singleBottomPanel, 1, 7);
        singleLayout.Dock = DockStyle.Fill;
        singleLayout.Name = "singleLayout";
        singleLayout.Padding = new Padding(6);
        singleLayout.RowCount = 8;
        singleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        singleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        singleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        singleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        singleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        singleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        singleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        singleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        singleLayout.SetColumnSpan(singleBrowseButton, 3);
        singleLayout.SetColumnSpan(singlePathBox, 3);
        singleLayout.SetColumnSpan(singleBottomPanel, 2);
        singleLayout.TabIndex = 0;
        //
        // singleBrowseButton
        //
        singleBrowseButton.Anchor = AnchorStyles.None;
        singleBrowseButton.FlatStyle = FlatStyle.Popup;
        singleBrowseButton.Font = new Font("Calibri", 9.75F);
        singleBrowseButton.Margin = new Padding(3, 6, 3, 6);
        singleBrowseButton.Name = "singleBrowseButton";
        singleBrowseButton.Size = new Size(100, 33);
        singleBrowseButton.TabIndex = 0;
        singleBrowseButton.Text = "Browse File";
        singleBrowseButton.Click += SingleBrowseButton_Click;
        //
        // singlePathBox
        //
        singlePathBox.AllowDrop = true;
        singlePathBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        singlePathBox.BackColor = SystemColors.ActiveCaption;
        singlePathBox.Font = new Font("Consolas", 9.75F);
        singlePathBox.Margin = new Padding(3, 3, 3, 12);
        singlePathBox.Name = "singlePathBox";
        singlePathBox.PlaceholderText = "Drop a file here, or click Browse File";
        singlePathBox.ReadOnly = true;
        singlePathBox.TabStop = false;
        singlePathBox.TextAlign = HorizontalAlignment.Center;
        //
        // md5Button
        //
        md5Button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        md5Button.FlatStyle = FlatStyle.Popup;
        md5Button.Font = new Font("Calibri", 9F);
        md5Button.Name = "md5Button";
        md5Button.Size = new Size(64, 25);
        md5Button.TabIndex = 1;
        md5Button.Text = "MD5";
        md5Button.Click += HashButton_Click;
        //
        // md5Box
        //
        md5Box.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        md5Box.Font = new Font("Consolas", 9.75F);
        md5Box.Name = "md5Box";
        md5Box.ReadOnly = true;
        md5Box.TabStop = false;
        //
        // md5CopyButton
        //
        md5CopyButton.Anchor = AnchorStyles.None;
        md5CopyButton.BackColor = Color.White;
        md5CopyButton.BackgroundImageLayout = ImageLayout.Stretch;
        md5CopyButton.Name = "md5CopyButton";
        md5CopyButton.Size = new Size(24, 24);
        md5CopyButton.TabIndex = 2;
        md5CopyButton.UseVisualStyleBackColor = false;
        md5CopyButton.Click += CopyButton_Click;
        //
        // sha1Button
        //
        sha1Button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sha1Button.FlatStyle = FlatStyle.Popup;
        sha1Button.Font = new Font("Calibri", 9F);
        sha1Button.Name = "sha1Button";
        sha1Button.Size = new Size(64, 25);
        sha1Button.TabIndex = 3;
        sha1Button.Text = "SHA-1";
        sha1Button.Click += HashButton_Click;
        //
        // sha1Box
        //
        sha1Box.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sha1Box.Font = new Font("Consolas", 9.75F);
        sha1Box.Name = "sha1Box";
        sha1Box.ReadOnly = true;
        sha1Box.TabStop = false;
        //
        // sha1CopyButton
        //
        sha1CopyButton.Anchor = AnchorStyles.None;
        sha1CopyButton.BackColor = Color.White;
        sha1CopyButton.BackgroundImageLayout = ImageLayout.Stretch;
        sha1CopyButton.Name = "sha1CopyButton";
        sha1CopyButton.Size = new Size(24, 24);
        sha1CopyButton.TabIndex = 4;
        sha1CopyButton.UseVisualStyleBackColor = false;
        sha1CopyButton.Click += CopyButton_Click;
        //
        // sha256Button
        //
        sha256Button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sha256Button.FlatStyle = FlatStyle.Popup;
        sha256Button.Font = new Font("Calibri", 9F);
        sha256Button.Name = "sha256Button";
        sha256Button.Size = new Size(64, 25);
        sha256Button.TabIndex = 5;
        sha256Button.Text = "SHA-256";
        sha256Button.Click += HashButton_Click;
        //
        // sha256Box
        //
        sha256Box.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sha256Box.Font = new Font("Consolas", 9.75F);
        sha256Box.Name = "sha256Box";
        sha256Box.ReadOnly = true;
        sha256Box.TabStop = false;
        //
        // sha256CopyButton
        //
        sha256CopyButton.Anchor = AnchorStyles.None;
        sha256CopyButton.BackColor = Color.White;
        sha256CopyButton.BackgroundImageLayout = ImageLayout.Stretch;
        sha256CopyButton.Name = "sha256CopyButton";
        sha256CopyButton.Size = new Size(24, 24);
        sha256CopyButton.TabIndex = 6;
        sha256CopyButton.UseVisualStyleBackColor = false;
        sha256CopyButton.Click += CopyButton_Click;
        //
        // sha512Button
        //
        sha512Button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sha512Button.FlatStyle = FlatStyle.Popup;
        sha512Button.Font = new Font("Calibri", 9F);
        sha512Button.Name = "sha512Button";
        sha512Button.Size = new Size(64, 25);
        sha512Button.TabIndex = 7;
        sha512Button.Text = "SHA-512";
        sha512Button.Click += HashButton_Click;
        //
        // sha512Box
        //
        sha512Box.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sha512Box.Font = new Font("Consolas", 9.75F);
        sha512Box.Name = "sha512Box";
        sha512Box.ReadOnly = true;
        sha512Box.TabStop = false;
        //
        // sha512CopyButton
        //
        sha512CopyButton.Anchor = AnchorStyles.None;
        sha512CopyButton.BackColor = Color.White;
        sha512CopyButton.BackgroundImageLayout = ImageLayout.Stretch;
        sha512CopyButton.Name = "sha512CopyButton";
        sha512CopyButton.Size = new Size(24, 24);
        sha512CopyButton.TabIndex = 8;
        sha512CopyButton.UseVisualStyleBackColor = false;
        sha512CopyButton.Click += CopyButton_Click;
        //
        // verifyButton
        //
        verifyButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        verifyButton.FlatStyle = FlatStyle.Popup;
        verifyButton.Font = new Font("Calibri", 9.75F);
        verifyButton.Name = "verifyButton";
        verifyButton.Size = new Size(64, 25);
        verifyButton.TabIndex = 9;
        verifyButton.Text = "Verify";
        verifyButton.Click += VerifyButton_Click;
        //
        // singleBottomPanel
        //
        singleBottomPanel.Anchor = AnchorStyles.None;
        singleBottomPanel.AutoSize = true;
        singleBottomPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        singleBottomPanel.Controls.Add(allButton);
        singleBottomPanel.Controls.Add(saveSingleButton);
        singleBottomPanel.Name = "singleBottomPanel";
        singleBottomPanel.WrapContents = false;
        //
        // allButton
        //
        allButton.FlatStyle = FlatStyle.Popup;
        allButton.Font = new Font("Calibri", 9.75F);
        allButton.Name = "allButton";
        allButton.Size = new Size(133, 32);
        allButton.TabIndex = 10;
        allButton.Text = "Calculate all four";
        allButton.Click += AllButton_Click;
        //
        // saveSingleButton
        //
        saveSingleButton.FlatStyle = FlatStyle.Popup;
        saveSingleButton.Font = new Font("Calibri", 9.75F);
        saveSingleButton.Name = "saveSingleButton";
        saveSingleButton.Size = new Size(133, 32);
        saveSingleButton.TabIndex = 11;
        saveSingleButton.Text = "Save all to text file";
        saveSingleButton.Click += SaveSingleButton_Click;
        //
        // tabMultiple
        //
        tabMultiple.Controls.Add(multipleLayout);
        tabMultiple.Name = "tabMultiple";
        tabMultiple.Padding = new Padding(3);
        tabMultiple.Text = "Multiple files";
        tabMultiple.UseVisualStyleBackColor = true;
        //
        // multipleLayout: [results (grows) | action buttons]
        //
        multipleLayout.ColumnCount = 2;
        multipleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        multipleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        multipleLayout.Controls.Add(multipleBrowseButton, 0, 0);
        multipleLayout.Controls.Add(multipleFilesBox, 0, 1);
        multipleLayout.Controls.Add(multipleOptionsPanel, 0, 2);
        multipleLayout.Controls.Add(multipleResultsBox, 0, 3);
        multipleLayout.Controls.Add(multipleActionsPanel, 1, 3);
        multipleLayout.Dock = DockStyle.Fill;
        multipleLayout.Name = "multipleLayout";
        multipleLayout.Padding = new Padding(6);
        multipleLayout.RowCount = 4;
        multipleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        multipleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        multipleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        multipleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        multipleLayout.SetColumnSpan(multipleBrowseButton, 2);
        multipleLayout.SetColumnSpan(multipleFilesBox, 2);
        multipleLayout.SetColumnSpan(multipleOptionsPanel, 2);
        multipleLayout.TabIndex = 0;
        //
        // multipleBrowseButton
        //
        multipleBrowseButton.Anchor = AnchorStyles.None;
        multipleBrowseButton.FlatStyle = FlatStyle.Popup;
        multipleBrowseButton.Font = new Font("Calibri", 9.75F);
        multipleBrowseButton.Margin = new Padding(3, 6, 3, 6);
        multipleBrowseButton.Name = "multipleBrowseButton";
        multipleBrowseButton.Size = new Size(100, 33);
        multipleBrowseButton.TabIndex = 0;
        multipleBrowseButton.Text = "Browse Files";
        multipleBrowseButton.Click += MultipleBrowseButton_Click;
        //
        // multipleFilesBox
        //
        multipleFilesBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        multipleFilesBox.BackColor = SystemColors.ActiveCaption;
        multipleFilesBox.Font = new Font("Consolas", 9.75F);
        multipleFilesBox.Name = "multipleFilesBox";
        multipleFilesBox.PlaceholderText = "Drop files here, or click Browse Files";
        multipleFilesBox.ReadOnly = true;
        multipleFilesBox.TabStop = false;
        multipleFilesBox.TextAlign = HorizontalAlignment.Center;
        //
        // multipleOptionsPanel
        //
        multipleOptionsPanel.Anchor = AnchorStyles.None;
        multipleOptionsPanel.AutoSize = true;
        multipleOptionsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        multipleOptionsPanel.Controls.Add(multipleChooseLabel);
        multipleOptionsPanel.Controls.Add(multipleAlgorithmBox);
        multipleOptionsPanel.Controls.Add(multipleCalculateButton);
        multipleOptionsPanel.Margin = new Padding(3, 6, 3, 6);
        multipleOptionsPanel.Name = "multipleOptionsPanel";
        multipleOptionsPanel.WrapContents = false;
        //
        // multipleChooseLabel
        //
        multipleChooseLabel.Anchor = AnchorStyles.Left;
        multipleChooseLabel.AutoSize = true;
        multipleChooseLabel.Font = new Font("Calibri", 9.75F, FontStyle.Bold);
        multipleChooseLabel.Name = "multipleChooseLabel";
        multipleChooseLabel.Text = "Choose hash:";
        //
        // multipleAlgorithmBox
        //
        multipleAlgorithmBox.Anchor = AnchorStyles.Left;
        multipleAlgorithmBox.DropDownStyle = ComboBoxStyle.DropDownList;
        multipleAlgorithmBox.Margin = new Padding(3, 3, 24, 3);
        multipleAlgorithmBox.Name = "multipleAlgorithmBox";
        multipleAlgorithmBox.Size = new Size(90, 23);
        multipleAlgorithmBox.TabIndex = 1;
        //
        // multipleCalculateButton
        //
        multipleCalculateButton.FlatStyle = FlatStyle.Popup;
        multipleCalculateButton.Font = new Font("Calibri", 9.75F);
        multipleCalculateButton.Name = "multipleCalculateButton";
        multipleCalculateButton.Size = new Size(100, 33);
        multipleCalculateButton.TabIndex = 2;
        multipleCalculateButton.Text = "Calculate";
        multipleCalculateButton.Click += MultipleCalculateButton_Click;
        //
        // multipleResultsBox
        //
        multipleResultsBox.Dock = DockStyle.Fill;
        multipleResultsBox.Font = new Font("Consolas", 9F);
        multipleResultsBox.Name = "multipleResultsBox";
        multipleResultsBox.ReadOnly = true;
        multipleResultsBox.TabStop = false;
        multipleResultsBox.Text = "";
        multipleResultsBox.WordWrap = false;
        //
        // multipleActionsPanel
        //
        multipleActionsPanel.AutoSize = true;
        multipleActionsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        multipleActionsPanel.Controls.Add(multipleCopyButton);
        multipleActionsPanel.Controls.Add(multipleSaveButton);
        multipleActionsPanel.Controls.Add(multipleOpenButton);
        multipleActionsPanel.FlowDirection = FlowDirection.TopDown;
        multipleActionsPanel.Name = "multipleActionsPanel";
        multipleActionsPanel.WrapContents = false;
        //
        // multipleCopyButton
        //
        multipleCopyButton.FlatStyle = FlatStyle.Popup;
        multipleCopyButton.Font = new Font("Calibri", 9.75F);
        multipleCopyButton.Name = "multipleCopyButton";
        multipleCopyButton.Size = new Size(84, 41);
        multipleCopyButton.TabIndex = 3;
        multipleCopyButton.Text = "Copy to clipboard";
        multipleCopyButton.Click += MultipleCopyButton_Click;
        //
        // multipleSaveButton
        //
        multipleSaveButton.FlatStyle = FlatStyle.Popup;
        multipleSaveButton.Font = new Font("Calibri", 9.75F);
        multipleSaveButton.Name = "multipleSaveButton";
        multipleSaveButton.Size = new Size(84, 41);
        multipleSaveButton.TabIndex = 4;
        multipleSaveButton.Text = "Save as text file";
        multipleSaveButton.Click += MultipleSaveButton_Click;
        //
        // multipleOpenButton
        //
        multipleOpenButton.FlatStyle = FlatStyle.Popup;
        multipleOpenButton.Font = new Font("Calibri", 9.75F);
        multipleOpenButton.Name = "multipleOpenButton";
        multipleOpenButton.Size = new Size(84, 41);
        multipleOpenButton.TabIndex = 5;
        multipleOpenButton.Text = "Open in text editor";
        multipleOpenButton.Click += MultipleOpenButton_Click;
        //
        // tabManual
        //
        tabManual.Controls.Add(manualLayout);
        tabManual.Name = "tabManual";
        tabManual.Padding = new Padding(3);
        tabManual.Text = "Manual input";
        tabManual.UseVisualStyleBackColor = true;
        //
        // manualLayout: [label | result (grows) | copy button]
        //
        manualLayout.ColumnCount = 3;
        manualLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        manualLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        manualLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
        manualLayout.Controls.Add(manualInstructionLabel, 0, 0);
        manualLayout.Controls.Add(manualInputBox, 0, 1);
        manualLayout.Controls.Add(manualBytesLabel, 0, 2);
        manualLayout.Controls.Add(manualOptionsPanel, 0, 3);
        manualLayout.Controls.Add(manualCalculateButton, 0, 4);
        manualLayout.Controls.Add(manualResultLabel, 0, 5);
        manualLayout.Controls.Add(manualResultBox, 1, 5);
        manualLayout.Controls.Add(manualCopyButton, 2, 5);
        manualLayout.Dock = DockStyle.Fill;
        manualLayout.Name = "manualLayout";
        manualLayout.Padding = new Padding(6);
        manualLayout.RowCount = 6;
        manualLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        manualLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        manualLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        manualLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        manualLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        manualLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        manualLayout.SetColumnSpan(manualInstructionLabel, 3);
        manualLayout.SetColumnSpan(manualInputBox, 3);
        manualLayout.SetColumnSpan(manualBytesLabel, 3);
        manualLayout.SetColumnSpan(manualOptionsPanel, 3);
        manualLayout.SetColumnSpan(manualCalculateButton, 3);
        manualLayout.TabIndex = 0;
        //
        // manualInstructionLabel
        //
        manualInstructionLabel.Anchor = AnchorStyles.None;
        manualInstructionLabel.AutoSize = true;
        manualInstructionLabel.Font = new Font("Calibri", 9.75F);
        manualInstructionLabel.Margin = new Padding(3, 3, 3, 6);
        manualInstructionLabel.Name = "manualInstructionLabel";
        manualInstructionLabel.Text = "Input bytes in hexadecimal (2 characters per byte):";
        //
        // manualInputBox
        //
        manualInputBox.DetectUrls = false;
        manualInputBox.Dock = DockStyle.Fill;
        manualInputBox.Font = new Font("Consolas", 9F);
        manualInputBox.Name = "manualInputBox";
        manualInputBox.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
        manualInputBox.TabIndex = 0;
        manualInputBox.Text = "";
        manualInputBox.TextChanged += ManualInputBox_TextChanged;
        manualInputBox.KeyPress += ManualInputBox_KeyPress;
        //
        // manualOptionsPanel
        //
        manualOptionsPanel.Anchor = AnchorStyles.None;
        manualOptionsPanel.AutoSize = true;
        manualOptionsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        manualOptionsPanel.Controls.Add(manualAutoCheck);
        manualOptionsPanel.Controls.Add(manualInputKindLabel);
        manualOptionsPanel.Controls.Add(manualInputKindBox);
        manualOptionsPanel.Controls.Add(manualChooseLabel);
        manualOptionsPanel.Controls.Add(manualAlgorithmBox);
        manualOptionsPanel.Margin = new Padding(3, 6, 3, 3);
        manualOptionsPanel.Name = "manualOptionsPanel";
        manualOptionsPanel.WrapContents = false;
        //
        // manualAutoCheck
        //
        manualAutoCheck.Anchor = AnchorStyles.Left;
        manualAutoCheck.AutoSize = true;
        manualAutoCheck.Checked = true;
        manualAutoCheck.CheckState = CheckState.Checked;
        manualAutoCheck.Margin = new Padding(3, 3, 18, 3);
        manualAutoCheck.Name = "manualAutoCheck";
        manualAutoCheck.TabIndex = 1;
        manualAutoCheck.Text = "Automatic calculation";
        manualAutoCheck.CheckedChanged += ManualSettings_Changed;
        //
        // manualInputKindLabel
        //
        manualInputKindLabel.Anchor = AnchorStyles.Left;
        manualInputKindLabel.AutoSize = true;
        manualInputKindLabel.Font = new Font("Calibri", 9.75F, FontStyle.Bold);
        manualInputKindLabel.Name = "manualInputKindLabel";
        manualInputKindLabel.Text = "Input:";
        //
        // manualInputKindBox
        //
        manualInputKindBox.Anchor = AnchorStyles.Left;
        manualInputKindBox.DropDownStyle = ComboBoxStyle.DropDownList;
        manualInputKindBox.Items.AddRange(new object[] { "Hexadecimal bytes", "Text (UTF-8)" });
        manualInputKindBox.Margin = new Padding(3, 3, 18, 3);
        manualInputKindBox.Name = "manualInputKindBox";
        manualInputKindBox.Size = new Size(130, 23);
        manualInputKindBox.TabIndex = 2;
        manualInputKindBox.SelectedIndexChanged += ManualInputKindBox_SelectedIndexChanged;
        //
        // manualChooseLabel
        //
        manualChooseLabel.Anchor = AnchorStyles.Left;
        manualChooseLabel.AutoSize = true;
        manualChooseLabel.Font = new Font("Calibri", 9.75F, FontStyle.Bold);
        manualChooseLabel.Name = "manualChooseLabel";
        manualChooseLabel.Text = "Choose hash:";
        //
        // manualAlgorithmBox
        //
        manualAlgorithmBox.Anchor = AnchorStyles.Left;
        manualAlgorithmBox.DropDownStyle = ComboBoxStyle.DropDownList;
        manualAlgorithmBox.Margin = new Padding(3);
        manualAlgorithmBox.Name = "manualAlgorithmBox";
        manualAlgorithmBox.Size = new Size(90, 23);
        manualAlgorithmBox.TabIndex = 3;
        manualAlgorithmBox.SelectedIndexChanged += ManualSettings_Changed;
        //
        // manualBytesLabel: byte counter under the input box, right-aligned
        //
        manualBytesLabel.Anchor = AnchorStyles.Right;
        manualBytesLabel.AutoSize = true;
        manualBytesLabel.Font = new Font("Consolas", 9F, FontStyle.Bold);
        manualBytesLabel.ForeColor = Color.FromArgb(0, 160, 0);
        manualBytesLabel.Margin = new Padding(3, 2, 3, 0);
        manualBytesLabel.Name = "manualBytesLabel";
        manualBytesLabel.Text = "0 bytes";
        //
        // manualCalculateButton
        //
        manualCalculateButton.Anchor = AnchorStyles.None;
        manualCalculateButton.FlatStyle = FlatStyle.Popup;
        manualCalculateButton.Font = new Font("Calibri", 9.75F);
        manualCalculateButton.Margin = new Padding(3, 6, 3, 6);
        manualCalculateButton.Name = "manualCalculateButton";
        manualCalculateButton.Size = new Size(100, 33);
        manualCalculateButton.TabIndex = 4;
        manualCalculateButton.Text = "Calculate";
        manualCalculateButton.Click += ManualCalculateButton_Click;
        //
        // manualResultLabel
        //
        manualResultLabel.Anchor = AnchorStyles.Left;
        manualResultLabel.AutoSize = true;
        manualResultLabel.Name = "manualResultLabel";
        manualResultLabel.Text = "Result:";
        //
        // manualResultBox
        //
        manualResultBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        manualResultBox.Font = new Font("Consolas", 9.75F);
        manualResultBox.Name = "manualResultBox";
        manualResultBox.ReadOnly = true;
        manualResultBox.TabStop = false;
        //
        // manualCopyButton
        //
        manualCopyButton.Anchor = AnchorStyles.None;
        manualCopyButton.BackColor = Color.White;
        manualCopyButton.BackgroundImageLayout = ImageLayout.Stretch;
        manualCopyButton.Name = "manualCopyButton";
        manualCopyButton.Size = new Size(24, 24);
        manualCopyButton.TabIndex = 5;
        manualCopyButton.UseVisualStyleBackColor = false;
        manualCopyButton.Click += ManualCopyButton_Click;
        //
        // MainForm
        //
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(640, 400);
        Controls.Add(tabControl);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(560, 420);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "#ashing";
        FormClosing += MainForm_FormClosing;
        DragDrop += MainForm_DragDrop;
        DragEnter += MainForm_DragEnter;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        singleBottomPanel.ResumeLayout(false);
        singleLayout.ResumeLayout(false);
        singleLayout.PerformLayout();
        tabSingle.ResumeLayout(false);
        multipleOptionsPanel.ResumeLayout(false);
        multipleOptionsPanel.PerformLayout();
        multipleActionsPanel.ResumeLayout(false);
        multipleLayout.ResumeLayout(false);
        multipleLayout.PerformLayout();
        tabMultiple.ResumeLayout(false);
        manualOptionsPanel.ResumeLayout(false);
        manualOptionsPanel.PerformLayout();
        manualLayout.ResumeLayout(false);
        manualLayout.PerformLayout();
        tabManual.ResumeLayout(false);
        tabControl.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem optionsMenu;
    private ToolStripMenuItem contextMenuMenuItem;
    private ToolStripMenuItem sendToMenuItem;
    private ToolStripMenuItem helpMenu;
    private ToolStripMenuItem aboutMenuItem;
    private ToolStripMenuItem websiteMenuItem;
    private ToolStripMenuItem donateMenuItem;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private ToolStripButton cancelButton;
    private ToolStripProgressBar progressBar;
    private TabControl tabControl;
    private TabPage tabSingle;
    private TableLayoutPanel singleLayout;
    private Button singleBrowseButton;
    private TextBox singlePathBox;
    private Button md5Button;
    private TextBox md5Box;
    private Button md5CopyButton;
    private Button sha1Button;
    private TextBox sha1Box;
    private Button sha1CopyButton;
    private Button sha256Button;
    private TextBox sha256Box;
    private Button sha256CopyButton;
    private Button sha512Button;
    private TextBox sha512Box;
    private Button sha512CopyButton;
    private Button verifyButton;
    private FlowLayoutPanel singleBottomPanel;
    private Button allButton;
    private Button saveSingleButton;
    private TabPage tabMultiple;
    private TableLayoutPanel multipleLayout;
    private Button multipleBrowseButton;
    private TextBox multipleFilesBox;
    private FlowLayoutPanel multipleOptionsPanel;
    private Label multipleChooseLabel;
    private ComboBox multipleAlgorithmBox;
    private Button multipleCalculateButton;
    private RichTextBox multipleResultsBox;
    private FlowLayoutPanel multipleActionsPanel;
    private Button multipleCopyButton;
    private Button multipleSaveButton;
    private Button multipleOpenButton;
    private TabPage tabManual;
    private TableLayoutPanel manualLayout;
    private Label manualInstructionLabel;
    private RichTextBox manualInputBox;
    private FlowLayoutPanel manualOptionsPanel;
    private CheckBox manualAutoCheck;
    private Label manualInputKindLabel;
    private ComboBox manualInputKindBox;
    private Label manualChooseLabel;
    private ComboBox manualAlgorithmBox;
    private Label manualBytesLabel;
    private Button manualCalculateButton;
    private Label manualResultLabel;
    private TextBox manualResultBox;
    private Button manualCopyButton;
    private ToolTip toolTip;
}
