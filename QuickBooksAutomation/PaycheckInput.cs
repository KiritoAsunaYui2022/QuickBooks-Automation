using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace QuickBooksAutomation
{
    internal static class PaycheckInput
    {
        // Bind the run to the process at the name match. QuickBooks can open new dialogs.
        public static uint ProcessAt(Point point) => ProcessOf(WindowFromPoint(point));

        private static uint ProcessOf(nint window)
        {
            if (window == 0 || GetWindowThreadProcessId(window, out uint id) == 0 ||
                id == Environment.ProcessId)
                return 0;

            return id;
        }

        private static bool HasFocus(Point point, uint process)
        {
            nint window = GetAncestor(WindowFromPoint(point), 2); // GA_ROOT
            return process != 0 && ProcessOf(window) == process && window == GetForegroundWindow();
        }

        public static bool TryAmount(string text, out decimal value)
        {
            value = 0;
            return Regex.IsMatch(text, @"^-?\$?(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]{1,2})?$")
                && decimal.TryParse(text, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US"), out value);
        }

        public static bool Click(Point point, uint process, bool doubleClick = false) =>
            HasFocus(point, process) &&
            (doubleClick ? MouseActions.TryDoubleClick(point) : MouseActions.TryClick(point));

        public static bool TryPasteAmount(Point point, uint process, string amount, CancellationToken token)
        {
            Clipboard.SetText(amount);
            token.ThrowIfCancellationRequested();
            if (!HasFocus(point, process))
                return false;

            SendKeys.SendWait("^v");
            return true;
        }

        [DllImport("user32.dll")]
        private static extern nint GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern nint WindowFromPoint(Point point);

        [DllImport("user32.dll")]
        private static extern nint GetAncestor(nint window, uint flags);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(nint window, out uint processId);
    }
}
