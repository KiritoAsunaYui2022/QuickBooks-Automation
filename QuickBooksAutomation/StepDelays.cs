namespace QuickBooksAutomation
{
    // The same row supplies the delay to the sequence and to Save Settings.
    internal sealed class StepDelay
    {
        private readonly Label from;
        private readonly Label to;
        private readonly NumericUpDown input;
        private readonly Label unit;

        public int Value
        {
            get => (int)input.Value;
            set => input.Value = value;
        }

        public bool Enabled
        {
            set => from.Enabled = to.Enabled = input.Enabled = unit.Enabled = value;
        }

        public StepDelay(TableLayoutPanel table, string source, Color sourceColor,
            string destination, Color destinationColor, int milliseconds)
        {
            int row = table.RowCount++;
            from = Caption(source, sourceColor);
            to = Caption("→  " + destination, destinationColor);
            input = new NumericUpDown
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Maximum = int.MaxValue,
                Increment = 50,
                Value = milliseconds,
                TextAlign = HorizontalAlignment.Right,
                TabIndex = row,
                Margin = new Padding(3, 2, 3, 3)
            };
            unit = new Label { Text = "ms", Anchor = AnchorStyles.Left, AutoSize = true };
            UpdateAccessibleName();
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.Controls.Add(from, 0, row);
            table.Controls.Add(to, 1, row);
            table.Controls.Add(input, 2, row);
            table.Controls.Add(unit, 3, row);
        }

        private static Label Caption(string text, Color color) => new()
        {
            Text = text,
            AutoSize = true,
            UseMnemonic = false,
            Anchor = AnchorStyles.Left,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = color
        };

        public void SetSource(string text, Color color)
        {
            from.Text = text;
            from.ForeColor = color;
            UpdateAccessibleName();
        }

        public void SetDestination(string text)
        {
            to.Text = "→  " + text;
            UpdateAccessibleName();
        }

        private void UpdateAccessibleName() =>
            input.AccessibleName = $"{from.Text} to {to.Text[3..]} delay in milliseconds";
    }

    internal sealed class StepDelays : TableLayoutPanel
    {
        public StepDelays()
        {
            Dock = DockStyle.Top;
            AutoSize = true;
            ColumnCount = 4;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7));
        }

        public StepDelay Add(CaptureOutline from, CaptureOutline to, int milliseconds,
            string? source = null, string? destination = null) =>
            new(this, source ?? from.Text, LabelColor(from), destination ?? to.Text, LabelColor(to), milliseconds);

        public static Color LabelColor(CaptureOutline box) => box.Text switch
        {
            "Get Name" => Color.FromArgb(21, 112, 67),
            "Get Amount" => Color.FromArgb(29, 90, 184),
            "Find Name" => Color.FromArgb(173, 50, 55),
            "Paycheck Details" => Color.FromArgb(185, 73, 7),
            _ => box.BackColor
        };
    }
}
