using System.Runtime.InteropServices;

namespace QuickBooksAutomation
{
    public partial class Form1
    {
        private const int ScanHotkeyId = 1;
        private const int StopHotkeyId = 2;
        private const int WmHotkey = 0x0312;
        private const uint ModNoRepeat = 0x4000;
        private bool scanHotkeyRegistered;
        private bool stopHotkeyRegistered;

        // Leave Esc available to Excel and QuickBooks whenever automation is idle.
        private void SetStopHotkey(bool running)
        {
            if (running && !stopHotkeyRegistered)
                stopHotkeyRegistered = RegisterHotKey(Handle, StopHotkeyId, ModNoRepeat, (uint)Keys.Escape);
            else if (!running && stopHotkeyRegistered)
            {
                UnregisterHotKey(Handle, StopHotkeyId);
                stopHotkeyRegistered = false;
            }

            stopButton.Text = running && !stopHotkeyRegistered ? "Stop" : "Stop (Esc)";
            Text = running
                ? stopHotkeyRegistered ? "QuickBooks Automation - Esc to stop" : "Esc unavailable - use Stop"
                : scanHotkeyRegistered ? "QuickBooks Automation - F8 to run paycheck"
                    : "QuickBooks Automation - F8 unavailable, use Run Paycheck";
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (DesignMode)
                return;

            scanHotkeyRegistered = RegisterHotKey(Handle, ScanHotkeyId, ModNoRepeat, (uint)Keys.F8);
            SetStopHotkey(activeScan != null);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WmHotkey && m.WParam == StopHotkeyId)
            {
                activeScan?.Cancel();
                return;
            }

            if (m.Msg == WmHotkey && m.WParam == ScanHotkeyId)
            {
                // The button stays disabled until the current scan finishes.
                if (scanHotkeyRegistered && button1.Enabled)
                    button1.PerformClick();

                return;
            }

            base.WndProc(ref m);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (stopHotkeyRegistered)
            {
                UnregisterHotKey(Handle, StopHotkeyId);
                stopHotkeyRegistered = false;
            }
            if (scanHotkeyRegistered)
            {
                UnregisterHotKey(Handle, ScanHotkeyId);
                scanHotkeyRegistered = false;
            }

            base.OnHandleDestroyed(e);
        }

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(nint window, int id, uint modifiers, uint key);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(nint window, int id);
    }
}
