using System.Text.Json;

namespace QuickBooksAutomation
{
    internal sealed record PaycheckOption(SavedBounds Bounds, int DelayMs, bool Enabled, bool DoubleClick);

    // Save the layout, timing and click options, never the contents of a scan.
    internal sealed record AppSettings(
        SavedBounds MainWindow, SavedBounds Green, SavedBounds Blue, SavedBounds Red,
        int GreenToBlueMs, int BlueToRedMs, bool Maximized,
        PaycheckSettings? Paycheck = null, PaycheckOption? OpenPaycheck = null)
    {
        private static readonly string SettingsPath = GetSettingsPath();

        private static string GetSettingsPath()
        {
#if DEBUG
            // Keep the editable solution's settings shared across local debug builds.
            for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder != null; folder = folder.Parent)
            {
                if (File.Exists(Path.Combine(folder.FullName, "QuickBooksAutomation.slnx")))
                    return Path.Combine(folder.FullName, "settings.json");
            }
#endif
            return Path.Combine(AppContext.BaseDirectory, "settings.json");
        }

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            RespectRequiredConstructorParameters = true
        };

        public void Save()
        {
            // Write beside the destination so a failed write leaves the previous save intact.
            string temporary = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonSerializer.Serialize(this, Options));
                File.Move(temporary, SettingsPath, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }

        public static AppSettings? Load()
        {
            string json;
            try
            {
                json = File.ReadAllText(SettingsPath);
            }
            catch (FileNotFoundException)
            {
                return null;
            }

            var settings = JsonSerializer.Deserialize<AppSettings>(json, Options);
            if (settings == null || !settings.MainWindow.IsValid() || !settings.Green.IsValid()
                || !settings.Blue.IsValid() || !settings.Red.IsValid()
                || settings.GreenToBlueMs < 0 || settings.BlueToRedMs < 0
                || (settings.Paycheck != null && !settings.Paycheck.IsValid())
                || (settings.OpenPaycheck is { } option && (!option.Bounds.IsValid() || option.DelayMs < 0)))
                throw new JsonException("Invalid window bounds or delays.");

            return settings;
        }
    }

    // Store outer window rectangles, including the colored headers and borders.
    internal readonly record struct SavedBounds(int X, int Y, int Width, int Height)
    {
        public static SavedBounds From(Rectangle r) => new(r.X, r.Y, r.Width, r.Height);

        public bool IsValid() => Width > 0 && Height > 0 &&
            (long)X + Width <= int.MaxValue && (long)Y + Height <= int.MaxValue;

        public Rectangle OnScreen(SavedBounds fallback)
        {
            Rectangle saved = new(X, Y, Width, Height);
            var screen = Screen.FromRectangle(saved);
            if (!screen.Bounds.IntersectsWith(saved))
            {
                // A disconnected monitor can leave every box at the same edge.
                saved.Location = new Point(fallback.X, fallback.Y);
                screen = Screen.FromPoint(saved.Location);
            }

            Rectangle area = screen.WorkingArea;
            int width = Math.Min(Width, area.Width);
            int height = Math.Min(Height, area.Height);
            return new Rectangle(
                Math.Clamp(saved.X, area.Left, area.Right - width),
                Math.Clamp(saved.Y, area.Top, area.Bottom - height),
                width, height);
        }
    }
}
