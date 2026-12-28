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
            findToPaycheckLabel = new Label();
            findToPaycheckDestinationLabel = new Label();
            findToPaycheckDelay = new NumericUpDown();
            findToPaycheckUnit = new Label();
            delayHeading = new Label();
            delayHint = new Label();
            greenToBlueLabel = new Label();
            greenToBlueDestinationLabel = new Label();
            greenToBlueDelay = new NumericUpDown();
            greenToBlueUnit = new Label();
            blueToRedLabel = new Label();
            blueToRedDestinationLabel = new Label();
            blueToRedDelay = new NumericUpDown();
            blueToRedUnit = new Label();
            findToDetailsLabel = new Label();
            findToDetailsDestinationLabel = new Label();
            findToDetailsDelay = new NumericUpDown();
            findToDetailsUnit = new Label();
            detailsToUnlockLabel = new Label();
            detailsToUnlockDestinationLabel = new Label();
            detailsToUnlockDelay = new NumericUpDown();
            detailsToUnlockUnit = new Label();
            unlockToPerDiemLabel = new Label();
            unlockToPerDiemDestinationLabel = new Label();
            unlockToPerDiemDelay = new NumericUpDown();
            unlockToPerDiemUnit = new Label();
            perDiemToOkLabel = new Label();
            perDiemToOkDestinationLabel = new Label();
            perDiemToOkDelay = new NumericUpDown();
            perDiemToOkUnit = new Label();
            okToSaveLabel = new Label();
            okToSaveDestinationLabel = new Label();
            okToSaveDelay = new NumericUpDown();
            okToSaveUnit = new Label();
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
            ((System.ComponentModel.ISupportInitialize)greenToBlueDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)blueToRedDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)findToPaycheckDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)findToDetailsDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)detailsToUnlockDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unlockToPerDiemDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)perDiemToOkDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)okToSaveDelay).BeginInit();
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
            // delayHeading
            //
            delayHeading.Name = "delayHeading";
            delayHeading.AutoSize = true;
            delayHeading.Location = new Point(21, 54);
            delayHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            delayHeading.UseMnemonic = false;
            delayHeading.Text = "Step Delays";
            //
            // delayHint
            //
            delayHint.Name = "delayHint";
            delayHint.AutoSize = true;
            delayHint.Location = new Point(313, 61);
            delayHint.ForeColor = SystemColors.GrayText;
            delayHint.UseMnemonic = false;
            delayHint.Text = "Set a delay to 0 ms to continue immediately.";
            //
            // greenToBlueLabel
            //
            greenToBlueLabel.Name = "greenToBlueLabel";
            greenToBlueLabel.AutoSize = true;
            greenToBlueLabel.Location = new Point(23, 99);
            greenToBlueLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            greenToBlueLabel.ForeColor = Color.FromArgb(21, 112, 67);
            greenToBlueLabel.UseMnemonic = false;
            greenToBlueLabel.Text = "Get Name";
            //
            // greenToBlueDestinationLabel
            //
            greenToBlueDestinationLabel.Name = "greenToBlueDestinationLabel";
            greenToBlueDestinationLabel.AutoSize = true;
            greenToBlueDestinationLabel.Location = new Point(172, 99);
            greenToBlueDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            greenToBlueDestinationLabel.ForeColor = Color.FromArgb(29, 90, 184);
            greenToBlueDestinationLabel.UseMnemonic = false;
            greenToBlueDestinationLabel.Text = "→  Get Amount";
            //
            // greenToBlueDelay
            //
            greenToBlueDelay.Name = "greenToBlueDelay";
            greenToBlueDelay.AccessibleName = "Get Name to Get Amount delay in milliseconds";
            greenToBlueDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            greenToBlueDelay.Location = new Point(418, 96);
            greenToBlueDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            greenToBlueDelay.Size = new Size(110, 23);
            greenToBlueDelay.TabIndex = 3;
            greenToBlueDelay.TextAlign = HorizontalAlignment.Right;
            //
            // greenToBlueUnit
            //
            greenToBlueUnit.Name = "greenToBlueUnit";
            greenToBlueUnit.AutoSize = true;
            greenToBlueUnit.Location = new Point(536, 99);
            greenToBlueUnit.UseMnemonic = false;
            greenToBlueUnit.Text = "ms";
            //
            // blueToRedLabel
            //
            blueToRedLabel.Name = "blueToRedLabel";
            blueToRedLabel.AutoSize = true;
            blueToRedLabel.Location = new Point(23, 134);
            blueToRedLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            blueToRedLabel.ForeColor = Color.FromArgb(29, 90, 184);
            blueToRedLabel.UseMnemonic = false;
            blueToRedLabel.Text = "Get Amount";
            //
            // blueToRedDestinationLabel
            //
            blueToRedDestinationLabel.Name = "blueToRedDestinationLabel";
            blueToRedDestinationLabel.AutoSize = true;
            blueToRedDestinationLabel.Location = new Point(172, 134);
            blueToRedDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            blueToRedDestinationLabel.ForeColor = Color.FromArgb(173, 50, 55);
            blueToRedDestinationLabel.UseMnemonic = false;
            blueToRedDestinationLabel.Text = "→  Find Name";
            //
            // blueToRedDelay
            //
            blueToRedDelay.Name = "blueToRedDelay";
            blueToRedDelay.AccessibleName = "Get Amount to Find Name delay in milliseconds";
            blueToRedDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            blueToRedDelay.Location = new Point(418, 131);
            blueToRedDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            blueToRedDelay.Size = new Size(110, 23);
            blueToRedDelay.TabIndex = 4;
            blueToRedDelay.TextAlign = HorizontalAlignment.Right;
            //
            // blueToRedUnit
            //
            blueToRedUnit.Name = "blueToRedUnit";
            blueToRedUnit.AutoSize = true;
            blueToRedUnit.Location = new Point(536, 134);
            blueToRedUnit.UseMnemonic = false;
            blueToRedUnit.Text = "ms";
            //
            // findToPaycheckLabel
            //
            findToPaycheckLabel.Name = "findToPaycheckLabel";
            findToPaycheckLabel.AutoSize = true;
            findToPaycheckLabel.Location = new Point(23, 169);
            findToPaycheckLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            findToPaycheckLabel.ForeColor = Color.FromArgb(173, 50, 55);
            findToPaycheckLabel.UseMnemonic = false;
            findToPaycheckLabel.Text = "Find Name";
            //
            // findToPaycheckDestinationLabel
            //
            findToPaycheckDestinationLabel.Name = "findToPaycheckDestinationLabel";
            findToPaycheckDestinationLabel.AutoSize = true;
            findToPaycheckDestinationLabel.Location = new Point(172, 169);
            findToPaycheckDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            findToPaycheckDestinationLabel.ForeColor = Color.FromArgb(159, 103, 0);
            findToPaycheckDestinationLabel.UseMnemonic = false;
            findToPaycheckDestinationLabel.Text = "→  Paycheck";
            //
            // findToPaycheckDelay
            //
            findToPaycheckDelay.Name = "findToPaycheckDelay";
            findToPaycheckDelay.AccessibleName = "Find Name to Paycheck delay in milliseconds";
            findToPaycheckDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            findToPaycheckDelay.Location = new Point(418, 166);
            findToPaycheckDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            findToPaycheckDelay.Size = new Size(110, 23);
            findToPaycheckDelay.TabIndex = 5;
            findToPaycheckDelay.TextAlign = HorizontalAlignment.Right;
            findToPaycheckDelay.Value = new decimal(new int[] { 500, 0, 0, 0 });
            //
            // findToPaycheckUnit
            //
            findToPaycheckUnit.Name = "findToPaycheckUnit";
            findToPaycheckUnit.AutoSize = true;
            findToPaycheckUnit.Location = new Point(536, 169);
            findToPaycheckUnit.UseMnemonic = false;
            findToPaycheckUnit.Text = "ms";
            //
            // findToDetailsLabel
            //
            findToDetailsLabel.Name = "findToDetailsLabel";
            findToDetailsLabel.AutoSize = true;
            findToDetailsLabel.Location = new Point(23, 204);
            findToDetailsLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            findToDetailsLabel.ForeColor = Color.FromArgb(173, 50, 55);
            findToDetailsLabel.UseMnemonic = false;
            findToDetailsLabel.Text = "Find Name";
            //
            // findToDetailsDestinationLabel
            //
            findToDetailsDestinationLabel.Name = "findToDetailsDestinationLabel";
            findToDetailsDestinationLabel.AutoSize = true;
            findToDetailsDestinationLabel.Location = new Point(172, 204);
            findToDetailsDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            findToDetailsDestinationLabel.ForeColor = Color.FromArgb(185, 73, 7);
            findToDetailsDestinationLabel.UseMnemonic = false;
            findToDetailsDestinationLabel.Text = "→  Paycheck Details";
            //
            // findToDetailsDelay
            //
            findToDetailsDelay.Name = "findToDetailsDelay";
            findToDetailsDelay.AccessibleName = "Find Name to Paycheck Details delay in milliseconds";
            findToDetailsDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            findToDetailsDelay.Location = new Point(418, 201);
            findToDetailsDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            findToDetailsDelay.Size = new Size(110, 23);
            findToDetailsDelay.TabIndex = 6;
            findToDetailsDelay.TextAlign = HorizontalAlignment.Right;
            findToDetailsDelay.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // findToDetailsUnit
            //
            findToDetailsUnit.Name = "findToDetailsUnit";
            findToDetailsUnit.AutoSize = true;
            findToDetailsUnit.Location = new Point(536, 204);
            findToDetailsUnit.UseMnemonic = false;
            findToDetailsUnit.Text = "ms";
            //
            // detailsToUnlockLabel
            //
            detailsToUnlockLabel.Name = "detailsToUnlockLabel";
            detailsToUnlockLabel.AutoSize = true;
            detailsToUnlockLabel.Location = new Point(23, 239);
            detailsToUnlockLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            detailsToUnlockLabel.ForeColor = Color.FromArgb(185, 73, 7);
            detailsToUnlockLabel.UseMnemonic = false;
            detailsToUnlockLabel.Text = "Paycheck Details";
            //
            // detailsToUnlockDestinationLabel
            //
            detailsToUnlockDestinationLabel.Name = "detailsToUnlockDestinationLabel";
            detailsToUnlockDestinationLabel.AutoSize = true;
            detailsToUnlockDestinationLabel.Location = new Point(172, 239);
            detailsToUnlockDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            detailsToUnlockDestinationLabel.ForeColor = Color.FromArgb(123, 56, 183);
            detailsToUnlockDestinationLabel.UseMnemonic = false;
            detailsToUnlockDestinationLabel.Text = "→  Unlock Net Pay";
            //
            // detailsToUnlockDelay
            //
            detailsToUnlockDelay.Name = "detailsToUnlockDelay";
            detailsToUnlockDelay.AccessibleName = "Paycheck Details to Unlock Net Pay delay in milliseconds";
            detailsToUnlockDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            detailsToUnlockDelay.Location = new Point(418, 236);
            detailsToUnlockDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            detailsToUnlockDelay.Size = new Size(110, 23);
            detailsToUnlockDelay.TabIndex = 7;
            detailsToUnlockDelay.TextAlign = HorizontalAlignment.Right;
            detailsToUnlockDelay.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // detailsToUnlockUnit
            //
            detailsToUnlockUnit.Name = "detailsToUnlockUnit";
            detailsToUnlockUnit.AutoSize = true;
            detailsToUnlockUnit.Location = new Point(536, 239);
            detailsToUnlockUnit.UseMnemonic = false;
            detailsToUnlockUnit.Text = "ms";
            //
            // unlockToPerDiemLabel
            //
            unlockToPerDiemLabel.Name = "unlockToPerDiemLabel";
            unlockToPerDiemLabel.AutoSize = true;
            unlockToPerDiemLabel.Location = new Point(23, 274);
            unlockToPerDiemLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            unlockToPerDiemLabel.ForeColor = Color.FromArgb(123, 56, 183);
            unlockToPerDiemLabel.UseMnemonic = false;
            unlockToPerDiemLabel.Text = "Unlock Net Pay";
            //
            // unlockToPerDiemDestinationLabel
            //
            unlockToPerDiemDestinationLabel.Name = "unlockToPerDiemDestinationLabel";
            unlockToPerDiemDestinationLabel.AutoSize = true;
            unlockToPerDiemDestinationLabel.Location = new Point(172, 274);
            unlockToPerDiemDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            unlockToPerDiemDestinationLabel.ForeColor = Color.FromArgb(0, 112, 115);
            unlockToPerDiemDestinationLabel.UseMnemonic = false;
            unlockToPerDiemDestinationLabel.Text = "→  Per Diem";
            //
            // unlockToPerDiemDelay
            //
            unlockToPerDiemDelay.Name = "unlockToPerDiemDelay";
            unlockToPerDiemDelay.AccessibleName = "Unlock Net Pay to Per Diem delay in milliseconds";
            unlockToPerDiemDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            unlockToPerDiemDelay.Location = new Point(418, 271);
            unlockToPerDiemDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            unlockToPerDiemDelay.Size = new Size(110, 23);
            unlockToPerDiemDelay.TabIndex = 8;
            unlockToPerDiemDelay.TextAlign = HorizontalAlignment.Right;
            unlockToPerDiemDelay.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // unlockToPerDiemUnit
            //
            unlockToPerDiemUnit.Name = "unlockToPerDiemUnit";
            unlockToPerDiemUnit.AutoSize = true;
            unlockToPerDiemUnit.Location = new Point(536, 274);
            unlockToPerDiemUnit.UseMnemonic = false;
            unlockToPerDiemUnit.Text = "ms";
            //
            // perDiemToOkLabel
            //
            perDiemToOkLabel.Name = "perDiemToOkLabel";
            perDiemToOkLabel.AutoSize = true;
            perDiemToOkLabel.Location = new Point(23, 309);
            perDiemToOkLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            perDiemToOkLabel.ForeColor = Color.FromArgb(0, 112, 115);
            perDiemToOkLabel.UseMnemonic = false;
            perDiemToOkLabel.Text = "Per Diem";
            //
            // perDiemToOkDestinationLabel
            //
            perDiemToOkDestinationLabel.Name = "perDiemToOkDestinationLabel";
            perDiemToOkDestinationLabel.AutoSize = true;
            perDiemToOkDestinationLabel.Location = new Point(172, 309);
            perDiemToOkDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            perDiemToOkDestinationLabel.ForeColor = Color.FromArgb(190, 30, 99);
            perDiemToOkDestinationLabel.UseMnemonic = false;
            perDiemToOkDestinationLabel.Text = "→  OK";
            //
            // perDiemToOkDelay
            //
            perDiemToOkDelay.Name = "perDiemToOkDelay";
            perDiemToOkDelay.AccessibleName = "Per Diem to OK delay in milliseconds";
            perDiemToOkDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            perDiemToOkDelay.Location = new Point(418, 306);
            perDiemToOkDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            perDiemToOkDelay.Size = new Size(110, 23);
            perDiemToOkDelay.TabIndex = 9;
            perDiemToOkDelay.TextAlign = HorizontalAlignment.Right;
            perDiemToOkDelay.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // perDiemToOkUnit
            //
            perDiemToOkUnit.Name = "perDiemToOkUnit";
            perDiemToOkUnit.AutoSize = true;
            perDiemToOkUnit.Location = new Point(536, 309);
            perDiemToOkUnit.UseMnemonic = false;
            perDiemToOkUnit.Text = "ms";
            //
            // okToSaveLabel
            //
            okToSaveLabel.Name = "okToSaveLabel";
            okToSaveLabel.AutoSize = true;
            okToSaveLabel.Location = new Point(23, 344);
            okToSaveLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            okToSaveLabel.ForeColor = Color.FromArgb(190, 30, 99);
            okToSaveLabel.UseMnemonic = false;
            okToSaveLabel.Text = "OK";
            //
            // okToSaveDestinationLabel
            //
            okToSaveDestinationLabel.Name = "okToSaveDestinationLabel";
            okToSaveDestinationLabel.AutoSize = true;
            okToSaveDestinationLabel.Location = new Point(172, 344);
            okToSaveDestinationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            okToSaveDestinationLabel.ForeColor = Color.FromArgb(48, 59, 75);
            okToSaveDestinationLabel.UseMnemonic = false;
            okToSaveDestinationLabel.Text = "→  Save & Close";
            //
            // okToSaveDelay
            //
            okToSaveDelay.Name = "okToSaveDelay";
            okToSaveDelay.AccessibleName = "OK to Save & Close delay in milliseconds";
            okToSaveDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            okToSaveDelay.Location = new Point(418, 341);
            okToSaveDelay.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            okToSaveDelay.Size = new Size(110, 23);
            okToSaveDelay.TabIndex = 10;
            okToSaveDelay.TextAlign = HorizontalAlignment.Right;
            okToSaveDelay.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // okToSaveUnit
            //
            okToSaveUnit.Name = "okToSaveUnit";
            okToSaveUnit.AutoSize = true;
            okToSaveUnit.Location = new Point(536, 344);
            okToSaveUnit.UseMnemonic = false;
            okToSaveUnit.Text = "ms";
            //
            // separator
            //
            separator.Name = "separator";
            separator.BackColor = SystemColors.ControlLight;
            separator.Location = new Point(24, 380);
            separator.Size = new Size(542, 1);
            //
            // openSettingsButton
            //
            openSettingsButton.Name = "openSettingsButton";
            openSettingsButton.Location = new Point(447, 437);
            openSettingsButton.Size = new Size(119, 29);
            openSettingsButton.TabIndex = 15;
            openSettingsButton.Text = "Open Settings";
            openSettingsButton.UseVisualStyleBackColor = true;
            openSettingsButton.Click += OpenSettings_Click;
            //
            // saveSettingsButton
            //
            saveSettingsButton.Name = "saveSettingsButton";
            saveSettingsButton.Location = new Point(24, 396);
            saveSettingsButton.Size = new Size(109, 35);
            saveSettingsButton.TabIndex = 11;
            saveSettingsButton.Text = "Save Settings";
            saveSettingsButton.UseVisualStyleBackColor = true;
            saveSettingsButton.Click += SaveSettings_Click;
            //
            // loadSettingsButton
            //
            loadSettingsButton.Name = "loadSettingsButton";
            loadSettingsButton.Location = new Point(140, 396);
            loadSettingsButton.Size = new Size(109, 35);
            loadSettingsButton.TabIndex = 12;
            loadSettingsButton.Text = "Load Settings";
            loadSettingsButton.UseVisualStyleBackColor = true;
            loadSettingsButton.Click += LoadSettings_Click;
            //
            // resetDefaultsButton
            //
            resetDefaultsButton.Name = "resetDefaultsButton";
            resetDefaultsButton.Location = new Point(256, 396);
            resetDefaultsButton.Size = new Size(109, 35);
            resetDefaultsButton.TabIndex = 13;
            resetDefaultsButton.Text = "Reset Defaults";
            resetDefaultsButton.UseVisualStyleBackColor = true;
            resetDefaultsButton.Click += ResetDefaults_Click;
            //
            // stopButton
            //
            stopButton.Name = "stopButton";
            stopButton.Location = new Point(372, 396);
            stopButton.Size = new Size(68, 35);
            stopButton.TabIndex = 14;
            stopButton.Text = "Stop";
            stopButton.UseVisualStyleBackColor = true;
            stopButton.Enabled = false;
            stopButton.ForeColor = Color.Firebrick;
            stopButton.Click += StopButton_Click;
            //
            // button1
            //
            button1.Name = "button1";
            button1.Location = new Point(447, 396);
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
            scanStatus.Location = new Point(23, 442);
            scanStatus.Size = new Size(416, 27);
            scanStatus.UseMnemonic = false;
            scanStatus.ForeColor = SystemColors.ControlDarkDark;
            scanStatus.Text = "Ready";
            //
            // resultsSeparator
            //
            resultsSeparator.Location = new Point(24, 473);
            resultsSeparator.Name = "resultsSeparator";
            resultsSeparator.Size = new Size(542, 1);
            resultsSeparator.BackColor = SystemColors.ControlLight;
            //
            // resultsHeading
            //
            resultsHeading.Location = new Point(21, 488);
            resultsHeading.Name = "resultsHeading";
            resultsHeading.Size = new Size(104, 30);
            resultsHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            resultsHeading.Text = "Results";
            //
            // resultStatus
            //
            resultStatus.Location = new Point(131, 487);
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
            nameCaption.Location = new Point(22, 529);
            nameCaption.Name = "nameCaption";
            nameCaption.Size = new Size(334, 19);
            nameCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nameCaption.Text = "Name";
            //
            // nameResult
            //
            nameResult.Location = new Point(24, 551);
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
            amountCaption.Location = new Point(374, 529);
            amountCaption.Name = "amountCaption";
            amountCaption.Size = new Size(190, 19);
            amountCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            amountCaption.Text = "Amount";
            //
            // amountResult
            //
            amountResult.Location = new Point(376, 551);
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
            ocrCaption.Location = new Point(22, 588);
            ocrCaption.Name = "ocrCaption";
            ocrCaption.Size = new Size(334, 19);
            ocrCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ocrCaption.Text = "Recognized text";
            //
            // ocrResult
            //
            ocrResult.Location = new Point(24, 611);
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
            coordinatesCaption.Location = new Point(374, 588);
            coordinatesCaption.Name = "coordinatesCaption";
            coordinatesCaption.Size = new Size(190, 19);
            coordinatesCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            coordinatesCaption.Text = "Match coordinates";
            //
            // coordinatesResult
            //
            coordinatesResult.Location = new Point(376, 611);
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
            AutoScroll = true;
            ClientSize = new Size(590, 733);
            TopMost = true;
            Controls.Add(usePaycheck);
            Controls.Add(nameClickMode);
            Controls.Add(paycheckClickMode);
            Controls.Add(findToPaycheckLabel);
            Controls.Add(findToPaycheckDestinationLabel);
            Controls.Add(findToPaycheckDelay);
            Controls.Add(findToPaycheckUnit);
            Controls.Add(delayHeading);
            Controls.Add(delayHint);
            Controls.Add(greenToBlueLabel);
            Controls.Add(greenToBlueDestinationLabel);
            Controls.Add(greenToBlueDelay);
            Controls.Add(greenToBlueUnit);
            Controls.Add(blueToRedLabel);
            Controls.Add(blueToRedDestinationLabel);
            Controls.Add(blueToRedDelay);
            Controls.Add(blueToRedUnit);
            Controls.Add(findToDetailsLabel);
            Controls.Add(findToDetailsDestinationLabel);
            Controls.Add(findToDetailsDelay);
            Controls.Add(findToDetailsUnit);
            Controls.Add(detailsToUnlockLabel);
            Controls.Add(detailsToUnlockDestinationLabel);
            Controls.Add(detailsToUnlockDelay);
            Controls.Add(detailsToUnlockUnit);
            Controls.Add(unlockToPerDiemLabel);
            Controls.Add(unlockToPerDiemDestinationLabel);
            Controls.Add(unlockToPerDiemDelay);
            Controls.Add(unlockToPerDiemUnit);
            Controls.Add(perDiemToOkLabel);
            Controls.Add(perDiemToOkDestinationLabel);
            Controls.Add(perDiemToOkDelay);
            Controls.Add(perDiemToOkUnit);
            Controls.Add(okToSaveLabel);
            Controls.Add(okToSaveDestinationLabel);
            Controls.Add(okToSaveDelay);
            Controls.Add(okToSaveUnit);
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
            ((System.ComponentModel.ISupportInitialize)greenToBlueDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)blueToRedDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)findToPaycheckDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)findToDetailsDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)detailsToUnlockDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)unlockToPerDiemDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)perDiemToOkDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)okToSaveDelay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox usePaycheck;
        private Label nameClickMode;
        private ComboBox paycheckClickMode;
        private Label findToPaycheckLabel;
        private Label findToPaycheckDestinationLabel;
        private NumericUpDown findToPaycheckDelay;
        private Label findToPaycheckUnit;
        private Label delayHeading;
        private Label delayHint;
        private Label greenToBlueLabel;
        private Label greenToBlueDestinationLabel;
        private NumericUpDown greenToBlueDelay;
        private Label greenToBlueUnit;
        private Label blueToRedLabel;
        private Label blueToRedDestinationLabel;
        private NumericUpDown blueToRedDelay;
        private Label blueToRedUnit;
        private Label findToDetailsLabel;
        private Label findToDetailsDestinationLabel;
        private NumericUpDown findToDetailsDelay;
        private Label findToDetailsUnit;
        private Label detailsToUnlockLabel;
        private Label detailsToUnlockDestinationLabel;
        private NumericUpDown detailsToUnlockDelay;
        private Label detailsToUnlockUnit;
        private Label unlockToPerDiemLabel;
        private Label unlockToPerDiemDestinationLabel;
        private NumericUpDown unlockToPerDiemDelay;
        private Label unlockToPerDiemUnit;
        private Label perDiemToOkLabel;
        private Label perDiemToOkDestinationLabel;
        private NumericUpDown perDiemToOkDelay;
        private Label perDiemToOkUnit;
        private Label okToSaveLabel;
        private Label okToSaveDestinationLabel;
        private NumericUpDown okToSaveDelay;
        private Label okToSaveUnit;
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
