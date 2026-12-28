namespace QuickBooksAutomation
{
    public partial class Form1
    {
        private readonly PaycheckSetup paycheck;
        private CancellationTokenSource? activeScan;
        private readonly CaptureOutline paycheckOutline = new("Paycheck",
            Color.FromArgb(159, 103, 0), new Rectangle(480, 130, 148, 30));

        private int StepCount => usePaycheck.Checked ? 9 : 8;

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
                if (Bounds.Contains(target) ||
                    !PaycheckInput.Click(target, process, doubleClick: paycheckClickMode.SelectedIndex == 1))
                {
                    ShowStatus("Stopped at Paycheck. Check the active window and box.", Color.Firebrick);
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
                if (Bounds.Contains(point) || !PaycheckInput.Click(point, process))
                {
                    ShowStatus($"Stopped at {box.Text}. Check the active window and box.", Color.Firebrick);
                    return;
                }

                if (i == 2 && !PaycheckInput.TryPasteAmount(point, process, amount, token))
                {
                    ShowStatus("Window lost focus. Stopped before pasting Per Diem.", Color.Firebrick);
                    return;
                }
            }

            ShowStatus("Save & Close clicked", Color.FromArgb(21, 112, 67));
        }

        private static Point CenterOf(CaptureOutline outline)
        {
            var box = outline.CaptureBounds;
            return new Point(box.Left + box.Width / 2, box.Top + box.Height / 2);
        }
    }
}
