namespace QuickBooksAutomation
{
    public partial class Form1 : Form
    {
        private readonly StepDelay returnClickDelay, repeatDelay;
        private readonly ScreenTextReader reader = new ScreenTextReader();
        private readonly CaptureOutline searchOutline = new("Find Name", Color.Red, new Rectangle(100, 200, 250, 400));
        private readonly CaptureOutline nameOutline = new("Get Name", Color.FromArgb(34, 177, 76), new Rectangle(100, 110, 150, 30));
        private readonly CaptureOutline numberOutline = new("Get Amount", Color.Blue, new Rectangle(270, 110, 150, 30));

        private readonly CaptureOutline fillColorOutline = new("Fill Color", Color.FromArgb(13, 112, 155), new Rectangle(480, 550, 148, 30));
        private readonly CaptureOutline downArrowOutline = new("Down Arrow", Color.FromArgb(131, 76, 50), new Rectangle(480, 620, 148, 30));

        // Retain the pair until the next scan. Keep leading zeros and formatting.
        private string? targetName;
        private string? targetNumber;

        public Form1()
        {
            InitializeComponent();
            var delays = new StepDelays();
            delays.SuspendLayout();
            greenToBlueDelay = delays.Add(nameOutline, numberOutline, 0);
            blueToRedDelay = delays.Add(numberOutline, searchOutline, 0);
            moveToNameDelay = delays.Add(searchOutline, searchOutline, 100, "Move to match", "Double-click name");
            firstClickDelay = delays.Add(searchOutline, searchOutline, 650, "First click", "Double-click name");
            findToPaycheckDelay = delays.Add(searchOutline, paycheckOutline, 500);
            paycheck = new PaycheckSetup(delays, searchOutline);
            var returnToName = new ClickStep(nameOutline, delays.Add(paycheck.Yes.Box, nameOutline, 1000));
            returnClickDelay = delays.Add(nameOutline, nameOutline, 100, "Get Name click", "Double-click Get Name");
            excelSteps =
            [
                returnToName,
                new(fillColorOutline, delays.Add(nameOutline, fillColorOutline, 250)),
                new(numberOutline, delays.Add(fillColorOutline, numberOutline, 250)),
                new(fillColorOutline, delays.Add(numberOutline, fillColorOutline, 250)),
                new(downArrowOutline, delays.Add(fillColorOutline, downArrowOutline, 250))
            ];
            repeatDelay = delays.Add(downArrowOutline, nameOutline, 1000, destination: "Repeat Get Name");
            delayPanel.Controls.Add(delays);
            delays.ResumeLayout(true);
            AddOwnedForm(paycheckOutline);
            paycheckClickMode.SelectedIndex = 0;
            usePaycheck.CheckedChanged += (_, _) => UpdatePaycheckOption();
            clickFirst.CheckedChanged += (_, _) => UpdatePaycheckOption();
            UpdatePaycheckOption();
            repeatRun.CheckedChanged += (_, _) => UpdateRepeatOptions();
            focusGetName.CheckedChanged += (_, _) => UpdateRepeatOptions();
            UpdateRepeatOptions();

            FormClosed += (_, _) => activeScan?.Cancel();
            Shown += (_, _) =>
            {
                InitializeSettings();
                nameOutline.Show(this);
                numberOutline.Show(this);
                searchOutline.Show(this);
                fillColorOutline.Show(this);
                downArrowOutline.Show(this);
                paycheckOutline.Visible = usePaycheck.Checked;
                foreach (var box in paycheck.Boxes)
                    box.Show(this);
            };
        }

        private Task<string?> CopyFromBoxAsync(CaptureOutline outline, CancellationToken token)
        {
            Point center = CenterOf(outline);
            return Bounds.Contains(center)
                ? Task.FromResult<string?>(null)
                : NameSource.CopyTextAsync(center, excelTiming, token);
        }

        private void UpdateRepeatOptions()
        {
            repeatRun.Text = repeatRun.Checked ? "Repeat  ·  On" : "Repeat  ·  Off";
            repeatDelay.Enabled = repeatRun.Checked;
            returnClickDelay.Enabled = focusGetName.Checked;
        }

        private void SetScanning(bool scanning)
        {
            SetStopHotkey(scanning);
            saveSettingsButton.Enabled = !scanning;
            openSettingsButton.Enabled = !scanning;
            loadSettingsButton.Enabled = !scanning;
            resetDefaultsButton.Enabled = !scanning;
            delayPanel.Enabled = !scanning;
            usePaycheck.Enabled = !scanning;
            repeatRun.Enabled = focusGetName.Enabled = !scanning;
            clickFirst.Enabled = !scanning && !usePaycheck.Checked;
            paycheckClickMode.Enabled = !scanning && usePaycheck.Checked;
            stopButton.Enabled = scanning;
            scanStatus.Text = scanning ? $"Step 1 of {StepCount}   ·   Get Name" : "Ready";
            button1.Enabled = !scanning;
        }

        private void ShowStatus(string message, Color color)
        {
            resultStatus.Text = message;
            resultStatus.ForeColor = color;
        }

        private void ClearResults()
        {
            targetName = targetNumber = null;
            nameResult.Clear();
            amountResult.Clear();
            ocrResult.Clear();
            coordinatesResult.Clear();
            ShowStatus("Scanning…", SystemColors.ControlDarkDark);
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (activeScan != null || searchOutline.Capture ||
                nameOutline.Capture || numberOutline.Capture || paycheckOutline.Capture ||
                fillColorOutline.Capture || downArrowOutline.Capture ||
                paycheck.Boxes.Any(box => box.Capture))
                return;

            // Read the input options from disk. Keep unsaved positions and delay controls intact.
            if (!ReadInputOptions())
                return;

            using var scan = new CancellationTokenSource();
            activeScan = scan;
            CancellationToken token = scan.Token;
            bool waitingToRepeat = false;
            SetScanning(true);
            try
            {
                (string Name, decimal Amount)? previous = null;
                do
                {
                    token.ThrowIfCancellationRequested();
                    waitingToRepeat = false;
                    saveCloseClicked = false;
                    if (previous != null && !ReadInputOptions())
                    {
                        ShowStatus(scanStatus.Text, Color.Firebrick);
                        break;
                    }
                    scanStatus.Text = $"Step 1 of {StepCount}   ·   Get Name";
                    previous = await RunOnceAsync(previous, token);
                    if (previous == null || !repeatRun.Checked)
                        break;

                    waitingToRepeat = true;
                    scanStatus.Text = $"Repeating in {repeatDelay.Value} ms  ·  Stop to cancel";
                    await Task.Delay(repeatDelay.Value, token);
                } while (true);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                if (!IsDisposed)
                    ShowStatus(waitingToRepeat ? "Repeat stopped. Last run finished through Down Arrow."
                        : saveCloseClicked ? "Save & Close clicked. Remaining steps interrupted."
                        : "Stopped. Review any changes already made.", Color.SaddleBrown);
            }
            catch (Exception ex) when (ex is System.Runtime.InteropServices.ExternalException
                or InvalidOperationException or Tesseract.TesseractException)
            {
                if (!IsDisposed)
                    ShowStatus(saveCloseClicked ? "Save & Close clicked. Review before retrying."
                        : "Scan stopped. Check the active window, clipboard and OCR.", Color.Firebrick);
            }
            finally
            {
                activeScan = null;
                if (!IsDisposed)
                {
                    SetFramesVisible(true);
                    SetScanning(false);
                }
            }
        }

        private async Task<(string Name, decimal Amount)?> RunOnceAsync((string Name, decimal Amount)? previous, CancellationToken token)
        {
            ClearResults();
            // Later targets can overlap earlier ones. Hide the frames, keeping their positions.
            SetFramesVisible(false);
            string? name = await CopyFromBoxAsync(nameOutline, token);
            token.ThrowIfCancellationRequested();
            if (name == null)
            {
                ShowStatus("Could not copy the name. Check the green box.", Color.Firebrick);
                return null;
            }

            scanStatus.Text = $"Step 2 of {StepCount}   ·   Get Amount";
            await Task.Delay((int)greenToBlueDelay.Value, token);
            token.ThrowIfCancellationRequested();
            string? number = await CopyFromBoxAsync(numberOutline, token);
            token.ThrowIfCancellationRequested();
            if (number == null || !PaycheckInput.TryAmount(number, out decimal amount))
            {
                nameResult.Text = name;
                amountResult.Text = number ?? "";
                ShowStatus("Check the blue box. Use an amount such as 1,234.50.", Color.Firebrick);
                return null;
            }

            targetName = name;
            targetNumber = number;
            nameResult.Text = targetName;
            amountResult.Text = targetNumber;
            if (previous is { } last && amount == last.Amount &&
                string.Equals(name, last.Name, StringComparison.OrdinalIgnoreCase))
            {
                ShowStatus("Possible duplicate. Check the Excel row before restarting.", Color.Firebrick);
                return null;
            }

            scanStatus.Text = $"Step 3 of {StepCount}   ·   Find Name";
            await Task.Delay((int)blueToRedDelay.Value, token);
            token.ThrowIfCancellationRequested();
            // Keep the message loop responsive to Esc and Stop while OCR is busy.
            Rectangle area = searchOutline.CaptureBounds;
            await Task.Run(() => reader.ReadText(area, name), token);
            token.ThrowIfCancellationRequested();

            ocrResult.Text = reader.RecognizedText.ReplaceLineEndings(Environment.NewLine);
            coordinatesResult.Text = string.Join(Environment.NewLine,
                reader.MatchPositions.Select(p => $"X = {p.X}, Y = {p.Y}"));

            int count = reader.MatchPositions.Count;
            if (count != 1)
            {
                ShowStatus(count == 0 ? "No matches" : $"{count} matches. Narrow the red box to one person.",
                    Color.SaddleBrown);
                return null;
            }

            Point target = reader.MatchPositions[0];
            uint process = PaycheckInput.ProcessAt(target);
            if (process == 0 || Bounds.Contains(target) ||
                !await ClickMatchAsync(target, process, token))
            {
                ShowStatus("Could not click the matching name.", Color.Firebrick);
                return null;
            }

            ShowStatus("One match · Running paycheck steps", Color.DarkSlateBlue);
            if (!await RunStepsAsync(process, number, token))
                return null;
            return (name, amount);
        }
    }
}
