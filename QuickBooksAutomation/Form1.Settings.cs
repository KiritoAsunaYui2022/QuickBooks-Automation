using System.Diagnostics;
using System.Text.Json;

namespace QuickBooksAutomation
{
    public partial class Form1
    {
        private AppSettings defaultSettings = null!;
        private ExcelTiming excelTiming = new();
        private PaycheckChecks paycheckChecks = new();

        private AppSettings CurrentSettings() => new(
            SavedBounds.From(WindowState == FormWindowState.Normal ? Bounds : RestoreBounds),
            SavedBounds.From(nameOutline.Bounds),
            SavedBounds.From(numberOutline.Bounds),
            SavedBounds.From(searchOutline.Bounds),
            (int)greenToBlueDelay.Value, (int)blueToRedDelay.Value,
            WindowState == FormWindowState.Maximized, paycheck.Snapshot(),
            new PaycheckOption(SavedBounds.From(paycheckOutline.Bounds), (int)findToPaycheckDelay.Value,
                usePaycheck.Checked, paycheckClickMode.SelectedIndex == 1),
            SavedBounds.From(fillColorOutline.Bounds), SavedBounds.From(downArrowOutline.Bounds),
            excelTiming, paycheckChecks,
            new FindNameSettings(clickFirst.Checked, moveToNameDelay.Value, firstClickDelay.Value),
            excelSteps.Select(step => step.Delay.Value).ToArray(),
            new RepeatSettings(repeatRun.Checked, repeatDelay.Value),
            new ReturnToNameSettings(focusGetName.Checked, returnClickDelay.Value));

        private void InitializeSettings()
        {
            // Capture the designer defaults after Windows applies display scaling.
            Rectangle area = Screen.FromControl(this).WorkingArea;
            Height = Math.Min(Height, Math.Max(MinimumSize.Height, area.Height - 48));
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
                Height = Math.Max(settings.MainWindow.Height, MinimumSize.Height)
            };
            Bounds = window.OnScreen(defaultSettings.MainWindow);
            nameOutline.Bounds = settings.Green.OnScreen(defaultSettings.Green);
            numberOutline.Bounds = settings.Blue.OnScreen(defaultSettings.Blue);
            searchOutline.Bounds = settings.Red.OnScreen(defaultSettings.Red);
            SavedBounds fill = settings.FillColor ?? defaultSettings.FillColor!.Value;
            SavedBounds down = settings.DownArrow ?? defaultSettings.DownArrow!.Value;
            fillColorOutline.Bounds = fill.OnScreen(defaultSettings.FillColor!.Value);
            downArrowOutline.Bounds = down.OnScreen(defaultSettings.DownArrow!.Value);
            greenToBlueDelay.Value = settings.GreenToBlueMs;
            blueToRedDelay.Value = settings.BlueToRedMs;
            var find = settings.FindName ?? new FindNameSettings();
            moveToNameDelay.Value = find.MoveToClickMs;
            firstClickDelay.Value = find.ClickToDoubleClickMs;
            clickFirst.Checked = find.ClickFirst;
            var repeat = settings.Repeat ?? new RepeatSettings();
            repeatRun.Checked = repeat.Enabled;
            repeatDelay.Value = repeat.DelayMs;
            var focus = settings.ReturnToGetName ?? new ReturnToNameSettings();
            focusGetName.Checked = focus.DoubleClickAfterSingle;
            returnClickDelay.Value = focus.ClickToDoubleClickMs;
            var gaps = settings.GetExcelStepDelays();
            for (int i = 0; i < excelSteps.Length; i++)
                excelSteps[i].Delay.Value = gaps[i];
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
            return inputsMoved || stepsMoved || optionMoved ||
                settings.FillColor != SavedBounds.From(fillColorOutline.Bounds) ||
                settings.DownArrow != SavedBounds.From(downArrowOutline.Bounds);
        }

        // JSON-only preferences are read on every run and before saving the layout.
        private bool ReadInputOptions()
        {
            try
            {
                AppSettings? saved = AppSettings.Load();
                excelTiming = saved?.ExcelTiming ?? new();
                paycheckChecks = saved?.PaycheckChecks ?? new();
                return true;
            }
            catch (JsonException)
            {
                scanStatus.Text = "Invalid settings.json. Use Open Settings to correct it.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                scanStatus.Text = "Could not read settings.json. Check file access.";
            }
            return false;
        }

        private void OpenSettings_Click(object sender, EventArgs e)
        {
            try
            {
                // Upgrade old files without overwriting saved positions with unsaved UI changes.
                var saved = AppSettings.Load();
                if (saved == null)
                    CurrentSettings().Save();
                else if (saved.ExcelTiming == null || saved.PaycheckChecks == null ||
                    saved.FillColor == null || saved.DownArrow == null || saved.FindName == null ||
                    saved.ExcelStepDelaysMs == null || saved.Paycheck?.HasConfirmations != true ||
                    saved.Repeat == null || saved.ReturnToGetName == null)
                {
                    var current = paycheck.Snapshot();
                    var steps = saved.Paycheck ?? current;
                    (saved with
                    {
                        Paycheck = steps with
                        {
                            UnlockOk = steps.UnlockOk ?? current.UnlockOk,
                            SaveAnyways = steps.SaveAnyways ?? current.SaveAnyways,
                            Yes = steps.Yes ?? current.Yes
                        },
                        FindName = saved.FindName ?? new(),
                        Repeat = saved.Repeat ?? new(),
                        ReturnToGetName = saved.ReturnToGetName ?? new(),
                        ExcelStepDelaysMs = saved.GetExcelStepDelays(),
                        ExcelTiming = saved.ExcelTiming ?? new(),
                        PaycheckChecks = saved.PaycheckChecks ?? new(),
                        FillColor = saved.FillColor ?? SavedBounds.From(fillColorOutline.Bounds),
                        DownArrow = saved.DownArrow ?? SavedBounds.From(downArrowOutline.Bounds)
                    }).Save();
                }
            }
            catch (JsonException)
            {
                // Leave the original file intact and open it for correction.
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                scanStatus.Text = "Could not prepare settings.json. Check file access.";
                return;
            }

            try
            {
                using var editor = Process.Start(new ProcessStartInfo("notepad.exe")
                {
                    ArgumentList = { AppSettings.SettingsPath }
                });
                scanStatus.Text = "Save in Notepad. Input options apply on the next run.";
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                scanStatus.Text = "Could not open Notepad. Edit settings.json manually.";
            }
        }

        private void SaveSettings_Click(object sender, EventArgs e)
        {
            if (!ReadInputOptions())
                return;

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
                    ? "Position all boxes, including OK (Unlock), Save Anyways and Yes."
                    : "Settings loaded. Check targets before running. Confirmations are automatic.";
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
