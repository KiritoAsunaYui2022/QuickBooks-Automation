using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace QuickBooksAutomation
{
    internal static class PaycheckInput
    {
        // Remember the process under the name for the optional same-process check.
        public static uint ProcessAt(Point point) => ProcessOf(WindowFromPoint(point));

        private static uint ProcessOf(nint window)
        {
            if (window == 0 || GetWindowThreadProcessId(window, out uint id) == 0 ||
                id == Environment.ProcessId)
                return 0;

            return id;
        }

        private static string? TargetProblem(Point point, uint process, Rectangle form, PaycheckChecks checks)
        {
            if (checks.CheckFormOverlap && form.Contains(point))
                return "Form1 covers the target.";

            if (checks.RequireSameProcess || checks.RequireActiveWindow)
            {
                nint window = GetAncestor(WindowFromPoint(point), 2); // GA_ROOT
                if (checks.RequireSameProcess && (process == 0 || ProcessOf(window) != process))
                    return "Different process from Find Name.";
                if (checks.RequireActiveWindow && (window == 0 || window != GetForegroundWindow()))
                    return "Target window is inactive.";
            }

            return null;
        }

        public static bool TryAmount(string text, out decimal value)
        {
            value = 0;
            return Regex.IsMatch(text, @"^-?\$?(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]{1,2})?$")
                && decimal.TryParse(text, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US"), out value);
        }

        // Return the specific reason for stopping, or null after the requested input.
        public static string? Click(Point point, uint process, Rectangle form, PaycheckChecks checks,
            bool doubleClick = false)
        {
            string? problem = TargetProblem(point, process, form, checks);
            if (problem != null)
                return problem;
            if (!MouseActions.TryMoveTo(point))
                return "Could not position the pointer.";

            bool accepted = MouseActions.SendClicks(doubleClick);
            return checks.CheckClickAccepted && !accepted ? "Windows did not accept the click." : null;
        }

        public static string? PasteAmount(Point point, uint process, Rectangle form, PaycheckChecks checks,
            string amount, CancellationToken token)
        {
            Clipboard.SetText(amount);
            token.ThrowIfCancellationRequested();
            string? problem = TargetProblem(point, process, form, checks);
            if (problem != null)
                return problem;

            SendKeys.SendWait("^v");
            return null;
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
