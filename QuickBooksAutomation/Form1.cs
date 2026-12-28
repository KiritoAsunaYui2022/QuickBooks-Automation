namespace QuickBooksAutomation
{
    public partial class Form1 : Form
    {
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
            paycheck = new PaycheckSetup(findToDetailsDelay, detailsToUnlockDelay,
                unlockToPerDiemDelay, perDiemToOkDelay, okToSaveDelay);

            excelSteps = [nameOutline, fillColorOutline, numberOutline, fillColorOutline, downArrowOutline];
            AddOwnedForm(paycheckOutline);
            paycheckClickMode.SelectedIndex = 0;
            usePaycheck.CheckedChanged += (_, _) => UpdatePaycheckOption();
            UpdatePaycheckOption();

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

        private void SetScanning(bool scanning)
        {
            saveSettingsButton.Enabled = !scanning;
            openSettingsButton.Enabled = !scanning;
            loadSettingsButton.Enabled = !scanning;
            resetDefaultsButton.Enabled = !scanning;
            foreach (var delay in Controls.OfType<NumericUpDown>())
                delay.Enabled = !scanning;

            usePaycheck.Enabled = !scanning;
            paycheckClickMode.Enabled = findToPaycheckDelay.Enabled = !scanning && usePaycheck.Checked;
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
            saveCloseClicked = false;
            CancellationToken token = scan.Token;
            SetScanning(true);
            try
            {
                ClearResults();
                // Later targets can overlap earlier ones. Hide the frames, keeping their positions.
                SetFramesVisible(false);
                string? name = await CopyFromBoxAsync(nameOutline, token);
                token.ThrowIfCancellationRequested();
                if (name == null)
                {
                    ShowStatus("Could not copy the name. Check the green box.", Color.Firebrick);
                    return;
                }

                scanStatus.Text = $"Step 2 of {StepCount}   ·   Get Amount";
                await Task.Delay((int)greenToBlueDelay.Value, token);
                token.ThrowIfCancellationRequested();
                string? number = await CopyFromBoxAsync(numberOutline, token);
                token.ThrowIfCancellationRequested();
                if (number == null || !PaycheckInput.TryAmount(number, out _))
                {
                    nameResult.Text = name;
                    amountResult.Text = number ?? "";
                    ShowStatus("Check the blue box. Use an amount such as 1,234.50.", Color.Firebrick);
                    return;
                }

                targetName = name;
                targetNumber = number;
                scanStatus.Text = $"Step 3 of {StepCount}   ·   Find Name";
                await Task.Delay((int)blueToRedDelay.Value, token);
                token.ThrowIfCancellationRequested();
                reader.ReadText(searchOutline.CaptureBounds, targetName);

                nameResult.Text = targetName;
                amountResult.Text = targetNumber;
                ocrResult.Text = reader.RecognizedText.ReplaceLineEndings(Environment.NewLine);
                coordinatesResult.Text = string.Join(Environment.NewLine,
                    reader.MatchPositions.Select(p => $"X = {p.X}, Y = {p.Y}"));

                int count = reader.MatchPositions.Count;
                if (count != 1)
                {
                    ShowStatus(count == 0 ? "No matches" : $"{count} matches. Narrow the red box to one person.",
                        Color.SaddleBrown);
                    return;
                }

                Point target = reader.MatchPositions[0];
                uint process = PaycheckInput.ProcessAt(target);
                if (process == 0 || Bounds.Contains(target) ||
                    !(usePaycheck.Checked ? MouseActions.TryClick(target) : MouseActions.TryDoubleClick(target)))
                {
                    ShowStatus("Could not click the matching name.", Color.Firebrick);
                    return;
                }

                ShowStatus("One match · Running paycheck steps", Color.DarkSlateBlue);
                await RunStepsAsync(process, targetNumber, token);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                if (!IsDisposed)
                    ShowStatus(saveCloseClicked ? "Save & Close clicked. Excel steps interrupted."
                        : "Stopped. Review any changes already made.", Color.SaddleBrown);
            }
            catch (Exception ex) when (ex is System.Runtime.InteropServices.ExternalException
                or InvalidOperationException or Tesseract.TesseractException)
            {
                if (!IsDisposed)
                    ShowStatus(saveCloseClicked ? "Save & Close clicked. Check Excel before retrying."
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
    }
}
