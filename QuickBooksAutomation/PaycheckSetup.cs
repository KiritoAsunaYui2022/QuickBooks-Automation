namespace QuickBooksAutomation
{
    internal sealed record PaycheckTarget(SavedBounds Bounds, int DelayMs)
    {
        public bool IsValid() => Bounds.IsValid() && DelayMs >= 0;
    }

    // Keep the five original targets in their v1/v2 order on disk.
    internal sealed record PaycheckSettings(PaycheckTarget[] Steps,
        PaycheckTarget? UnlockOk = null, PaycheckTarget? SaveAnyways = null,
        int SaveAnywaysAgainMs = 1000, PaycheckTarget? Yes = null)
    {
        public bool IsValid() => Steps is { Length: 5 } && Steps.All(step => step?.IsValid() == true)
            && UnlockOk?.IsValid() != false && SaveAnyways?.IsValid() != false
            && SaveAnywaysAgainMs >= 0 && Yes?.IsValid() != false;

        [System.Text.Json.Serialization.JsonIgnore]
        public bool HasConfirmations => UnlockOk != null && SaveAnyways != null && Yes != null;
    }

    internal sealed record ClickStep(CaptureOutline Box, StepDelay Delay)
    {
        public PaycheckTarget Snapshot() => new(SavedBounds.From(Box.Bounds), Delay.Value);

        public bool Restore(PaycheckTarget target, PaycheckTarget fallback)
        {
            Box.Bounds = target.Bounds.OnScreen(fallback.Bounds);
            Delay.Value = target.DelayMs;
            return target.Bounds != SavedBounds.From(Box.Bounds);
        }
    }

    internal sealed class PaycheckSetup
    {
        private readonly ClickStep[] original;
        private readonly ClickStep unlockOk, saveAnyways, repeat;
        public ClickStep[] Steps { get; }
        public CaptureOutline[] Boxes { get; }
        public ClickStep Details => original[0];
        public ClickStep PerDiem => original[2];
        public ClickStep SaveClose => original[4];
        public ClickStep Yes { get; }

        public PaycheckSetup(StepDelays delays, CaptureOutline findName)
        {
            var area = Screen.PrimaryScreen!.WorkingArea;
            int left = area.Left + Math.Min(480, Math.Max(12, area.Width - 180));
            Rectangle Row(int index) => new(left, area.Top + 200 + index * 70, 148, 30);
            Rectangle Prompt(int index) => new(left - 116, area.Top + 200 + index * 70, 102, 30);

            var details = new CaptureOutline("Paycheck Details", Color.FromArgb(202, 86, 10), Row(0));
            var unlock = new CaptureOutline("Unlock Net Pay", Color.FromArgb(123, 56, 183), Row(1));
            var confirm = new CaptureOutline("OK (Unlock)", Color.FromArgb(75, 93, 177), Prompt(0));
            var anyway = new CaptureOutline("Save Anyways", Color.FromArgb(158, 49, 109), Prompt(1));
            var perDiem = new CaptureOutline("Per Diem", Color.FromArgb(0, 124, 126), Row(2));
            var ok = new CaptureOutline("OK", Color.FromArgb(202, 36, 113), Row(3));
            var save = new CaptureOutline("Save & Close", Color.FromArgb(48, 59, 75), Row(4));
            var yes = new CaptureOutline("Yes", Color.FromArgb(91, 119, 23), Prompt(2));

            // Build the delay list and the actual clicks from the same ordered transitions.
            ClickStep Step(CaptureOutline from, CaptureOutline to, string? src = null, string? dst = null) =>
                new(to, delays.Add(from, to, 1000, src, dst));

            var open = Step(findName, details);
            var unlockPay = Step(details, unlock);
            unlockOk = Step(unlock, confirm);
            var paste = Step(confirm, perDiem);
            var accept = Step(perDiem, ok);
            saveAnyways = Step(ok, anyway, dst: "Save Anyways (1)");
            repeat = Step(anyway, anyway, "Save Anyways (1)", "Save Anyways (2)");
            var close = Step(anyway, save, "Save Anyways (2)");
            Yes = Step(save, yes);
            original = [open, unlockPay, paste, accept, close];
            Steps = [open, unlockPay, unlockOk, paste, accept, saveAnyways, repeat, close, Yes];
            Boxes = Steps.Select(s => s.Box).Distinct().ToArray();
        }

        public PaycheckSettings Snapshot() => new(original.Select(s => s.Snapshot()).ToArray(),
            unlockOk.Snapshot(), saveAnyways.Snapshot(), repeat.Delay.Value, Yes.Snapshot());

        public bool Restore(PaycheckSettings settings, PaycheckSettings defaults)
        {
            bool moved = !settings.HasConfirmations;
            for (int i = 0; i < original.Length; i++)
                moved |= original[i].Restore(settings.Steps[i], defaults.Steps[i]);

            moved |= unlockOk.Restore(settings.UnlockOk ?? defaults.UnlockOk!, defaults.UnlockOk!);
            moved |= saveAnyways.Restore(settings.SaveAnyways ?? defaults.SaveAnyways!, defaults.SaveAnyways!);
            repeat.Delay.Value = settings.SaveAnywaysAgainMs;
            moved |= Yes.Restore(settings.Yes ?? defaults.Yes!, defaults.Yes!);
            return moved;
        }
    }
}
