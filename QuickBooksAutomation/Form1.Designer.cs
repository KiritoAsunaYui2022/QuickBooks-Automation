namespace QuickBooksAutomation
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            usePaycheck = new CheckBox();
            nameClickMode = new Label();
            paycheckClickMode = new ComboBox();
            clickFirst = new CheckBox();
            focusGetName = new CheckBox();
            repeatRun = new CheckBox();
            delayHeading = new Label();
            delayHint = new Label();
            delayPanel = new Panel();
            separator = new Panel();
            openSettingsButton = new Button();
            saveSettingsButton = new Button();
            loadSettingsButton = new Button();
            resetDefaultsButton = new Button();
            stopButton = new Button();
            button1 = new Button();
            scanStatus = new Label();
            resultsSeparator = new Panel();
            resultsHeading = new Label();
            resultStatus = new Label();
            nameCaption = new Label();
            nameResult = new TextBox();
            amountCaption = new Label();
            amountResult = new TextBox();
            ocrCaption = new Label();
            ocrResult = new TextBox();
            coordinatesCaption = new Label();
            coordinatesResult = new TextBox();
            SuspendLayout();
            //
            // usePaycheck
            //
            usePaycheck.Appearance = Appearance.Button;
            usePaycheck.Name = "usePaycheck";
            usePaycheck.Location = new Point(24, 13);
            usePaycheck.Size = new Size(148, 31);
            usePaycheck.Text = "Paycheck step  ·  Off";
            usePaycheck.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            usePaycheck.TextAlign = ContentAlignment.MiddleCenter;
            usePaycheck.UseVisualStyleBackColor = true;
            usePaycheck.TabIndex = 1;
            //
            // nameClickMode
            //
            nameClickMode.Name = "nameClickMode";
            nameClickMode.Location = new Point(180, 13);
            nameClickMode.Size = new Size(178, 31);
            nameClickMode.Text = "Find Name  ·  Double-click";
            nameClickMode.TextAlign = ContentAlignment.MiddleCenter;
            nameClickMode.ForeColor = Color.FromArgb(173, 50, 55);
            //
            // paycheckClickMode
            //
            paycheckClickMode.Name = "paycheckClickMode";
            paycheckClickMode.AccessibleName = "Paycheck click type";
            paycheckClickMode.Location = new Point(371, 17);
            paycheckClickMode.Size = new Size(195, 23);
            paycheckClickMode.DropDownStyle = ComboBoxStyle.DropDownList;
            paycheckClickMode.Items.AddRange(new object[] { "Paycheck  ·  Single click", "Paycheck  ·  Double-click" });
            paycheckClickMode.TabIndex = 2;
            //
            // focusGetName
            //
            focusGetName.Name = "focusGetName";
            focusGetName.AutoSize = true;
            focusGetName.Location = new Point(25, 78);
            focusGetName.Text = "Get Name after Yes  ·  Single-click first, then double-click";
            focusGetName.TabIndex = 4;
            focusGetName.UseVisualStyleBackColor = true;
            //
            // repeatRun
            //
            repeatRun.Name = "repeatRun";
            repeatRun.Appearance = Appearance.Button;
            repeatRun.Location = new Point(151, 102);
            repeatRun.Size = new Size(121, 29);
            repeatRun.Text = "Repeat  ·  Off";
            repeatRun.TextAlign = ContentAlignment.MiddleCenter;
            repeatRun.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            repeatRun.TabIndex = 5;
            repeatRun.UseVisualStyleBackColor = true;
            //
            // delayHeading
            //
            delayHeading.Name = "delayHeading";
            delayHeading.AutoSize = true;
            delayHeading.Location = new Point(21, 104);
            delayHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            delayHeading.UseMnemonic = false;
            delayHeading.Text = "Step Delays";
            //
            // delayHint
            //
            delayHint.Name = "delayHint";
            delayHint.AutoSize = true;
            delayHint.Location = new Point(304, 111);
            delayHint.ForeColor = SystemColors.GrayText;
            delayHint.UseMnemonic = false;
            delayHint.Text = "Set a delay to 0 ms to continue immediately.";
            //
            // clickFirst
            //
            clickFirst.Name = "clickFirst";
            clickFirst.AutoSize = true;
            clickFirst.Location = new Point(25, 53);
            clickFirst.Text = "Find Name  ·  Single-click first, then double-click";
            clickFirst.TabIndex = 3;
            clickFirst.UseVisualStyleBackColor = true;
            //
            // delayPanel
            //
            delayPanel.Name = "delayPanel";
            delayPanel.Location = new Point(22, 142);
            delayPanel.Size = new Size(551, 515);
            delayPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            delayPanel.AutoScroll = true;
            delayPanel.TabIndex = 6;
            //
            // separator
            //
            separator.Name = "separator";
            separator.BackColor = SystemColors.ControlLight;
            separator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            separator.Location = new Point(24, 668);
            separator.Size = new Size(542, 1);
            //
            // openSettingsButton
            //
            openSettingsButton.Name = "openSettingsButton";
            openSettingsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            openSettingsButton.Location = new Point(447, 725);
            openSettingsButton.Size = new Size(119, 29);
            openSettingsButton.TabIndex = 15;
            openSettingsButton.Text = "Open Settings";
            openSettingsButton.UseVisualStyleBackColor = true;
            openSettingsButton.Click += OpenSettings_Click;
            //
            // saveSettingsButton
            //
            saveSettingsButton.Name = "saveSettingsButton";
            saveSettingsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            saveSettingsButton.Location = new Point(24, 684);
            saveSettingsButton.Size = new Size(109, 35);
            saveSettingsButton.TabIndex = 11;
            saveSettingsButton.Text = "Save Settings";
            saveSettingsButton.UseVisualStyleBackColor = true;
            saveSettingsButton.Click += SaveSettings_Click;
            //
            // loadSettingsButton
            //
            loadSettingsButton.Name = "loadSettingsButton";
            loadSettingsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            loadSettingsButton.Location = new Point(140, 684);
            loadSettingsButton.Size = new Size(109, 35);
            loadSettingsButton.TabIndex = 12;
            loadSettingsButton.Text = "Load Settings";
            loadSettingsButton.UseVisualStyleBackColor = true;
            loadSettingsButton.Click += LoadSettings_Click;
            //
            // resetDefaultsButton
            //
            resetDefaultsButton.Name = "resetDefaultsButton";
            resetDefaultsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            resetDefaultsButton.Location = new Point(256, 684);
            resetDefaultsButton.Size = new Size(109, 35);
            resetDefaultsButton.TabIndex = 13;
            resetDefaultsButton.Text = "Reset Defaults";
            resetDefaultsButton.UseVisualStyleBackColor = true;
            resetDefaultsButton.Click += ResetDefaults_Click;
            //
            // stopButton
            //
            stopButton.Name = "stopButton";
            stopButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            stopButton.Location = new Point(372, 684);
            stopButton.Size = new Size(68, 35);
            stopButton.TabIndex = 14;
            stopButton.Text = "Stop (Esc)";
            stopButton.Padding = Padding.Empty;
            stopButton.UseVisualStyleBackColor = true;
            stopButton.Enabled = false;
            stopButton.ForeColor = Color.Firebrick;
            stopButton.Click += StopButton_Click;
            //
            // button1
            //
            button1.Name = "button1";
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.Location = new Point(447, 684);
            button1.Size = new Size(119, 35);
            button1.TabIndex = 0;
            button1.Text = "Run Paycheck";
            button1.UseVisualStyleBackColor = true;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Click += button1_Click;
            //
            // scanStatus
            //
            scanStatus.Name = "scanStatus";
            scanStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            scanStatus.Location = new Point(23, 730);
            scanStatus.Size = new Size(416, 27);
            scanStatus.UseMnemonic = false;
            scanStatus.ForeColor = SystemColors.ControlDarkDark;
            scanStatus.Text = "Ready";
            //
            // resultsSeparator
            //
            resultsSeparator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            resultsSeparator.Location = new Point(24, 761);
            resultsSeparator.Name = "resultsSeparator";
            resultsSeparator.Size = new Size(542, 1);
            resultsSeparator.BackColor = SystemColors.ControlLight;
            //
            // resultsHeading
            //
            resultsHeading.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            resultsHeading.Location = new Point(21, 776);
            resultsHeading.Name = "resultsHeading";
            resultsHeading.Size = new Size(104, 30);
            resultsHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            resultsHeading.Text = "Results";
            //
            // resultStatus
            //
            resultStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            resultStatus.Location = new Point(131, 775);
            resultStatus.Name = "resultStatus";
            resultStatus.Size = new Size(435, 30);
            resultStatus.TextAlign = ContentAlignment.MiddleRight;
            resultStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resultStatus.ForeColor = SystemColors.ControlDarkDark;
            resultStatus.Text = "No scan yet";
            resultStatus.UseMnemonic = false;
            //
            // nameCaption
            //
            nameCaption.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nameCaption.Location = new Point(22, 817);
            nameCaption.Name = "nameCaption";
            nameCaption.Size = new Size(334, 19);
            nameCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nameCaption.Text = "Name";
            //
            // nameResult
            //
            nameResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nameResult.Location = new Point(24, 839);
            nameResult.Name = "nameResult";
            nameResult.Size = new Size(334, 23);
            nameResult.AccessibleName = "Name";
            nameResult.ReadOnly = true;
            nameResult.BackColor = SystemColors.Window;
            nameResult.BorderStyle = BorderStyle.FixedSingle;
            nameResult.TabIndex = 16;
            nameResult.PlaceholderText = "—";
            //
            // amountCaption
            //
            amountCaption.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            amountCaption.Location = new Point(374, 817);
            amountCaption.Name = "amountCaption";
            amountCaption.Size = new Size(190, 19);
            amountCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            amountCaption.Text = "Amount";
            //
            // amountResult
            //
            amountResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            amountResult.Location = new Point(376, 839);
            amountResult.Name = "amountResult";
            amountResult.Size = new Size(190, 23);
            amountResult.AccessibleName = "Amount";
            amountResult.ReadOnly = true;
            amountResult.BackColor = SystemColors.Window;
            amountResult.BorderStyle = BorderStyle.FixedSingle;
            amountResult.TabIndex = 17;
            amountResult.PlaceholderText = "—";
            //
            // ocrCaption
            //
            ocrCaption.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ocrCaption.Location = new Point(22, 876);
            ocrCaption.Name = "ocrCaption";
            ocrCaption.Size = new Size(334, 19);
            ocrCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ocrCaption.Text = "Recognized text";
            //
            // ocrResult
            //
            ocrResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ocrResult.Location = new Point(24, 899);
            ocrResult.Name = "ocrResult";
            ocrResult.Size = new Size(334, 99);
            ocrResult.AccessibleName = "Recognized text";
            ocrResult.ReadOnly = true;
            ocrResult.BackColor = SystemColors.Window;
            ocrResult.BorderStyle = BorderStyle.FixedSingle;
            ocrResult.TabIndex = 18;
            ocrResult.Multiline = true;
            ocrResult.ScrollBars = ScrollBars.Vertical;
            //
            // coordinatesCaption
            //
            coordinatesCaption.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            coordinatesCaption.Location = new Point(374, 876);
            coordinatesCaption.Name = "coordinatesCaption";
            coordinatesCaption.Size = new Size(190, 19);
            coordinatesCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            coordinatesCaption.Text = "Match coordinates";
            //
            // coordinatesResult
            //
            coordinatesResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            coordinatesResult.Location = new Point(376, 899);
            coordinatesResult.Name = "coordinatesResult";
            coordinatesResult.Size = new Size(190, 99);
            coordinatesResult.AccessibleName = "Match coordinates";
            coordinatesResult.ReadOnly = true;
            coordinatesResult.BackColor = SystemColors.Window;
            coordinatesResult.BorderStyle = BorderStyle.FixedSingle;
            coordinatesResult.TabIndex = 19;
            coordinatesResult.Multiline = true;
            coordinatesResult.ScrollBars = ScrollBars.Vertical;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(590, 1021);
            MinimumSize = new Size(606, 620);
            TopMost = true;
            Controls.Add(usePaycheck);
            Controls.Add(nameClickMode);
            Controls.Add(paycheckClickMode);
            Controls.Add(delayHeading);
            Controls.Add(delayHint);
            Controls.Add(clickFirst);
            Controls.Add(focusGetName);
            Controls.Add(repeatRun);
            Controls.Add(delayPanel);
            Controls.Add(separator);
            Controls.Add(openSettingsButton);
            Controls.Add(saveSettingsButton);
            Controls.Add(loadSettingsButton);
            Controls.Add(resetDefaultsButton);
            Controls.Add(stopButton);
            Controls.Add(button1);
            Controls.Add(scanStatus);
            Controls.Add(resultsSeparator);
            Controls.Add(resultsHeading);
            Controls.Add(resultStatus);
            Controls.Add(nameCaption);
            Controls.Add(nameResult);
            Controls.Add(amountCaption);
            Controls.Add(amountResult);
            Controls.Add(ocrCaption);
            Controls.Add(ocrResult);
            Controls.Add(coordinatesCaption);
            Controls.Add(coordinatesResult);
            Name = "Form1";
            Text = "QuickBooks Automation";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox usePaycheck;
        private Label nameClickMode;
        private ComboBox paycheckClickMode;
        private CheckBox clickFirst;
        private CheckBox focusGetName;
        private CheckBox repeatRun;
        private Label delayHeading;
        private Label delayHint;
        private Panel delayPanel;
        private Panel separator;
        private Button openSettingsButton;
        private Button saveSettingsButton;
        private Button loadSettingsButton;
        private Button resetDefaultsButton;
        private Button stopButton;
        private Button button1;
        private Label scanStatus;
        private Panel resultsSeparator;
        private Label resultsHeading;
        private Label resultStatus;
        private Label nameCaption;
        private TextBox nameResult;
        private Label amountCaption;
        private TextBox amountResult;
        private Label ocrCaption;
        private TextBox ocrResult;
        private Label coordinatesCaption;
        private TextBox coordinatesResult;
    }
}
