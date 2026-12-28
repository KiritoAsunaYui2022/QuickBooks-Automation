using System.Text.Json;

namespace QuickBooksAutomation
{
    public partial class Form1
    {
        private AppSettings defaultSettings = null!;

        private AppSettings CurrentSettings() => new(
            SavedBounds.From(WindowState == FormWindowState.Normal ? Bounds : RestoreBounds),
            SavedBounds.From(nameOutline.Bounds),
            SavedBounds.From(numberOutline.Bounds),
            SavedBounds.From(searchOutline.Bounds),
            (int)greenToBlueDelay.Value, (int)blueToRedDelay.Value,
            WindowState == FormWindowState.Maximized, paycheck.Snapshot(),
            new PaycheckOption(SavedBounds.From(paycheckOutline.Bounds), (int)findToPaycheckDelay.Value,
                usePaycheck.Checked, paycheckClickMode.SelectedIndex == 1));

        private void InitializeSettings()
        {
            // Capture the designer defaults after Windows applies display scaling.
            Rectangle area = Screen.FromControl(this).WorkingArea;
            Location = new Point(Math.Max(area.Left, area.Right - Width - 24), area.Top + 24);
            defaultSettings = CurrentSettings();
            LoadSettings(startup: true);
        }

        private bool ApplySettings(AppSettings settings)
        {
            WindowState = FormWindowState.Normal;
            // Keep the saved position when loading an older, shorter layout.
            var window = settings.MainWindow with
            {
                Width = Math.Max(settings.MainWindow.Width, defaultSettings.MainWindow.Width),
                Height = Math.Max(settings.MainWindow.Height, defaultSettings.MainWindow.Height)
            };
            Bounds = window.OnScreen(defaultSettings.MainWindow);
            nameOutline.Bounds = settings.Green.OnScreen(defaultSettings.Green);
            numberOutline.Bounds = settings.Blue.OnScreen(defaultSettings.Blue);
            searchOutline.Bounds = settings.Red.OnScreen(defaultSettings.Red);
            greenToBlueDelay.Value = settings.GreenToBlueMs;
            blueToRedDelay.Value = settings.BlueToRedMs;
            if (settings.Maximized)
                WindowState = FormWindowState.Maximized;

            PaycheckSettings defaults = defaultSettings.Paycheck!;
            bool inputsMoved = settings.Green != SavedBounds.From(nameOutline.Bounds) ||
                settings.Blue != SavedBounds.From(numberOutline.Bounds) ||
                settings.Red != SavedBounds.From(searchOutline.Bounds);
            bool stepsMoved = paycheck.Restore(settings.Paycheck ?? defaults, defaults);

            PaycheckOption option = settings.OpenPaycheck ?? defaultSettings.OpenPaycheck!;
            paycheckOutline.Bounds = option.Bounds.OnScreen(defaultSettings.OpenPaycheck!.Bounds);
            findToPaycheckDelay.Value = option.DelayMs;
            paycheckClickMode.SelectedIndex = option.DoubleClick ? 1 : 0;
            usePaycheck.Checked = option.Enabled;
            bool optionMoved = option.Enabled && option.Bounds != SavedBounds.From(paycheckOutline.Bounds);
            return inputsMoved || stepsMoved || optionMoved;
        }

        private void SaveSettings_Click(object sender, EventArgs e)
        {
            try
            {
                CurrentSettings().Save();
                scanStatus.Text = "Settings saved.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                scanStatus.Text = "Could not save settings. Check write access to the settings folder.";
            }
        }

        private void LoadSettings_Click(object sender, EventArgs e) => LoadSettings(startup: false);

        private void LoadSettings(bool startup)
        {
            try
            {
                AppSettings? settings = AppSettings.Load();
                if (settings == null)
                {
                    if (!startup)
                        scanStatus.Text = "No saved settings yet. Choose Save Settings first.";
                    return;
                }

                bool moved = ApplySettings(settings);
                scanStatus.Text = moved || settings.Paycheck == null
                    ? "Position all visible boxes before running. Save & Close is automatic."
                    : "Settings loaded. The sequence ends with Save & Close.";
            }
            catch (JsonException)
            {
                scanStatus.Text = "Invalid settings.json. Current settings kept.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                scanStatus.Text = "Could not read settings.json. Current settings kept.";
            }
        }

        private void ResetDefaults_Click(object sender, EventArgs e)
        {
            ApplySettings(defaultSettings);
            scanStatus.Text = "Defaults restored. Choose Save Settings to keep them.";
        }
    }
}
