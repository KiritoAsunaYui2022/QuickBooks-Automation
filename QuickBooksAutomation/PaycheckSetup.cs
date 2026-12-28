namespace QuickBooksAutomation
{
    internal sealed record PaycheckTarget(SavedBounds Bounds, int DelayMs);

    // Older settings may include an Enabled flag. It no longer controls the sequence.
    internal sealed record PaycheckSettings(PaycheckTarget[] Steps)
    {
        public bool IsValid() => Steps is { Length: 5 } &&
            Steps.All(step => step != null && step.Bounds.IsValid() && step.DelayMs >= 0);
    }

    internal sealed class PaycheckSetup
    {
        private readonly NumericUpDown[] delays;
        public CaptureOutline[] Boxes { get; }
        public int DelayBefore(int step) => (int)delays[step].Value;

        public PaycheckSetup(NumericUpDown details, NumericUpDown unlock, NumericUpDown perDiem,
            NumericUpDown ok, NumericUpDown save)
        {
            delays = [details, unlock, perDiem, ok, save];
            var area = Screen.PrimaryScreen!.WorkingArea;
            int left = area.Left + Math.Min(480, Math.Max(12, area.Width - 180));
            Rectangle Row(int index) => new(left, area.Top + 200 + index * 70, 148, 30);
            Boxes =
            [
                new("Paycheck Details", Color.FromArgb(202, 86, 10), Row(0)),
                new("Unlock Net Pay", Color.FromArgb(123, 56, 183), Row(1)),
                new("Per Diem", Color.FromArgb(0, 124, 126), Row(2)),
                new("OK", Color.FromArgb(202, 36, 113), Row(3)),
                new("Save & Close", Color.FromArgb(48, 59, 75), Row(4))
            ];
        }

        public PaycheckSettings Snapshot() => new(Boxes.Select((box, i) =>
            new PaycheckTarget(SavedBounds.From(box.Bounds), DelayBefore(i))).ToArray());

        public bool Restore(PaycheckSettings settings, PaycheckSettings defaults)
        {
            bool moved = false;
            for (int i = 0; i < Boxes.Length; i++)
            {
                var step = settings.Steps[i];
                Boxes[i].Bounds = step.Bounds.OnScreen(defaults.Steps[i].Bounds);
                moved |= step.Bounds != SavedBounds.From(Boxes[i].Bounds);
                delays[i].Value = step.DelayMs;
            }
            return moved;
        }
    }
}
