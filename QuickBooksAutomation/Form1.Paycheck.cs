namespace QuickBooksAutomation
{
    public partial class Form1
    {
        private readonly PaycheckSetup paycheck;
        private CancellationTokenSource? activeScan;
        private readonly CaptureOutline paycheckOutline = new("Paycheck",
            Color.FromArgb(159, 103, 0), new Rectangle(480, 130, 148, 30));

        private bool saveCloseClicked;
        private int StepCount => (usePaycheck.Checked ? 4 : 3) + paycheck.Boxes.Length + excelSteps.Length;
        private readonly CaptureOutline[] excelSteps;

        private void UpdatePaycheckOption()
        {
            bool enabled = usePaycheck.Checked;
            usePaycheck.Text = enabled ? "Paycheck step  ·  On" : "Paycheck step  ·  Off";
            nameClickMode.Text = enabled ? "Find Name  ·  Single click" : "Find Name  ·  Double-click";
            paycheckClickMode.Enabled = enabled;
            findToPaycheckLabel.Enabled = findToPaycheckDestinationLabel.Enabled =
                findToPaycheckDelay.Enabled = findToPaycheckUnit.Enabled = enabled;
            findToDetailsLabel.Text = enabled ? "Paycheck" : "Find Name";
            findToDetailsLabel.ForeColor = enabled ? paycheckOutline.BackColor : findToPaycheckLabel.ForeColor;
            findToDetailsDelay.AccessibleName = $"{findToDetailsLabel.Text} to Paycheck Details delay in milliseconds";
            paycheckOutline.Visible = enabled && Visible && activeScan == null;
        }

        private void StopButton_Click(object sender, EventArgs e) => activeScan?.Cancel();

        private void SetFramesVisible(bool visible)
        {
            nameOutline.Visible = numberOutline.Visible = searchOutline.Visible = visible;
            fillColorOutline.Visible = downArrowOutline.Visible = visible;
            paycheckOutline.Visible = visible && usePaycheck.Checked;
            foreach (var box in paycheck.Boxes)
                box.Visible = visible;
        }

        private async Task RunStepsAsync(uint process, string amount, CancellationToken token)
        {
            if (usePaycheck.Checked)
            {
                scanStatus.Text = $"Step 4 of {StepCount}   ·   Paycheck";
                await Task.Delay((int)findToPaycheckDelay.Value, token);
                token.ThrowIfCancellationRequested();

                Point target = CenterOf(paycheckOutline);
                string? problem = PaycheckInput.Click(target, process, Bounds, paycheckChecks,
                    doubleClick: paycheckClickMode.SelectedIndex == 1);
                if (problem != null)
                {
                    ShowStatus($"Stopped at Paycheck. {problem}", Color.Firebrick);
                    return;
                }
            }

            int firstStep = usePaycheck.Checked ? 5 : 4;
            for (int i = 0; i < paycheck.Boxes.Length; i++)
            {
                var box = paycheck.Boxes[i];
                scanStatus.Text = $"Step {i + firstStep} of {StepCount}   ·   {box.Text}";
                await Task.Delay(paycheck.DelayBefore(i), token);
                token.ThrowIfCancellationRequested();

                Point point = CenterOf(box);
                string? problem = PaycheckInput.Click(point, process, Bounds, paycheckChecks);
                token.ThrowIfCancellationRequested();
                if (problem == null && i == 2)
                    problem = PaycheckInput.PasteAmount(point, process, Bounds, paycheckChecks, amount, token);

                if (problem != null)
                {
                    ShowStatus($"Stopped at {box.Text}. {problem}", Color.Firebrick);
                    return;
                }
            }

            saveCloseClicked = true;
            await FinishExcelAsync(firstStep + paycheck.Boxes.Length, token);
        }

        private async Task FinishExcelAsync(int firstStep, CancellationToken token)
        {
            // Reuse the two original cell targets. These steps only click, never copy or paste.
            for (int i = 0; i < excelSteps.Length; i++)
            {
                var box = excelSteps[i];
                scanStatus.Text = $"Step {firstStep + i} of {StepCount}   ·   {box.Text}";
                int delay = i == 0 ? excelTiming.AfterSaveAndCloseMs : excelTiming.BetweenClicksMs;
                await Task.Delay(delay, token);
                token.ThrowIfCancellationRequested();

                Point target = CenterOf(box);
                if (Bounds.Contains(target) ||
                    !await MouseActions.TryExcelClickAsync(target, excelTiming.MoveToClickMs, token))
                {
                    ShowStatus($"Save & Close clicked. Excel stopped at {box.Text}.", Color.Firebrick);
                    return;
                }
            }

            ShowStatus("Finished through Down Arrow.", Color.FromArgb(21, 112, 67));
        }

        private static Point CenterOf(CaptureOutline outline)
        {
            var box = outline.CaptureBounds;
            return new Point(box.Left + box.Width / 2, box.Top + box.Height / 2);
        }
    }
}
