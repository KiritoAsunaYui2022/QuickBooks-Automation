namespace QuickBooksAutomation
{
    public partial class Form1
    {
        private readonly PaycheckSetup paycheck;
        private CancellationTokenSource? activeScan;
        private readonly CaptureOutline paycheckOutline = new("Paycheck",
            Color.FromArgb(159, 103, 0), new Rectangle(480, 130, 148, 30));

        private bool saveCloseClicked;
        private int StepCount => (usePaycheck.Checked ? 4 : 3) + paycheck.Steps.Length + excelSteps.Length;
        private readonly ClickStep[] excelSteps;
        private readonly StepDelay greenToBlueDelay, blueToRedDelay, findToPaycheckDelay;
        private readonly StepDelay moveToNameDelay, firstClickDelay;

        private void UpdatePaycheckOption()
        {
            bool enabled = usePaycheck.Checked;
            usePaycheck.Text = enabled ? "Paycheck step  ·  On" : "Paycheck step  ·  Off";
            bool first = !enabled && clickFirst.Checked;
            nameClickMode.Text = enabled ? "Find Name  ·  Single click"
                : first ? "Find Name  ·  Click + double" : "Find Name  ·  Double-click";
            clickFirst.Enabled = !enabled;
            paycheckClickMode.Enabled = enabled;
            findToPaycheckDelay.Enabled = enabled;
            moveToNameDelay.SetDestination(enabled ? "Single-click name" : first ? "First click" : "Double-click name");
            firstClickDelay.Enabled = first;
            var source = enabled ? paycheckOutline : searchOutline;
            paycheck.Details.Delay.SetSource(source.Text, StepDelays.LabelColor(source));
            paycheckOutline.Visible = enabled && Visible && activeScan == null;
        }

        private async Task<bool> ClickMatchAsync(Point target, uint process, CancellationToken token)
        {
            bool StillOnMatch() => Cursor.Position == target && !Bounds.Contains(target)
                && PaycheckInput.ProcessAt(target) == process;

            token.ThrowIfCancellationRequested();
            if (!MouseActions.TryMoveTo(target))
                return false;

            await Task.Delay(moveToNameDelay.Value, token);
            token.ThrowIfCancellationRequested();
            if (!StillOnMatch())
                return false;

            // The separate Paycheck route only selects the row.
            if (usePaycheck.Checked)
                return MouseActions.SendClicks(doubleClick: false);

            if (clickFirst.Checked)
            {
                if (!MouseActions.SendClicks(doubleClick: false))
                    return false;
                await Task.Delay(firstClickDelay.Value, token);
                token.ThrowIfCancellationRequested();
                if (!StillOnMatch())
                    return false;
            }
            return MouseActions.SendClicks(doubleClick: true);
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

        private async Task<bool> RunStepsAsync(uint process, string amount, CancellationToken token)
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
                    return false;
                }
            }

            int firstStep = usePaycheck.Checked ? 5 : 4;
            for (int i = 0; i < paycheck.Steps.Length; i++)
            {
                var step = paycheck.Steps[i];
                var box = step.Box;
                scanStatus.Text = $"Step {i + firstStep} of {StepCount}   ·   {box.Text}";
                await Task.Delay(step.Delay.Value, token);
                token.ThrowIfCancellationRequested();

                Point point = CenterOf(box);
                string? problem = PaycheckInput.Click(point, process, Bounds, paycheckChecks);
                token.ThrowIfCancellationRequested();
                if (problem == null && step == paycheck.PerDiem)
                    problem = PaycheckInput.PasteAmount(point, process, Bounds, paycheckChecks, amount, token);

                if (problem != null)
                {
                    ShowStatus($"Stopped at {box.Text}. {problem}", Color.Firebrick);
                    return false;
                }

                if (step == paycheck.SaveClose)
                    saveCloseClicked = true;
            }

            return await FinishExcelAsync(firstStep + paycheck.Steps.Length, token);
        }

        private async Task<bool> FinishExcelAsync(int firstStep, CancellationToken token)
        {
            // Reuse the two original cell targets. These steps only click, never copy or paste.
            for (int i = 0; i < excelSteps.Length; i++)
            {
                var box = excelSteps[i].Box;
                scanStatus.Text = $"Step {firstStep + i} of {StepCount}   ·   {box.Text}";
                await Task.Delay(excelSteps[i].Delay.Value, token);
                token.ThrowIfCancellationRequested();

                Point target = CenterOf(box);
                // Only the return to Excel needs a focus click. Keep the initial copies unchanged.
                int? extraWait = i == 0 && focusGetName.Checked ? returnClickDelay.Value : null;
                if (Bounds.Contains(target) ||
                    !await MouseActions.TryExcelClickAsync(target, excelTiming.MoveToClickMs, token, extraWait))
                {
                    ShowStatus($"Save & Close clicked. Excel stopped at {box.Text}.", Color.Firebrick);
                    return false;
                }
            }

            ShowStatus("Finished through Down Arrow.", Color.FromArgb(21, 112, 67));
            return true;
        }

        private static Point CenterOf(CaptureOutline outline)
        {
            var box = outline.CaptureBounds;
            return new Point(box.Left + box.Width / 2, box.Top + box.Height / 2);
        }
    }
}
