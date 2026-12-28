using System.Runtime.InteropServices;

namespace QuickBooksAutomation
{
    internal static class NameSource
    {
        private const uint RootWindow = 2; // GA_ROOT

        public static async Task<string?> CopyTextAsync(Point center, ExcelTiming timing, CancellationToken token)
        {
            nint source = GetAncestor(WindowFromPoint(center), RootWindow);
            if (source == 0 || !await MouseActions.TryExcelClickAsync(center, timing.MoveToClickMs, token))
                return null;

            // Let Excel select the cell, then copy its value without entering edit mode.
            await Task.Delay(timing.ClickToCopyMs, token);
            token.ThrowIfCancellationRequested();
            if (GetForegroundWindow() != source || GetAncestor(WindowFromPoint(center), RootWindow) != source)
                return null;

            uint previous = GetClipboardSequenceNumber();
            SendKeys.SendWait("^c");

            // A copy can finish asynchronously, especially in Excel for the web.
            // Never use text left over from an earlier scan.
            for (int attempt = 0; attempt < 40; attempt++)
            {
                await Task.Delay(50, token);
                if (GetForegroundWindow() != source)
                    return null;

                uint current = GetClipboardSequenceNumber();
                if (current == 0 || current == previous)
                    continue;

                try
                {
                    // Excel may append one row terminator. Keep tabs until multi-cell checks finish.
                    string text = Clipboard.GetText();
                    if (text.Length == 0)
                        continue;

                    if (text.EndsWith("\r\n", StringComparison.Ordinal))
                        text = text[..^2];
                    else if (text.EndsWith('\n') || text.EndsWith('\r'))
                        text = text[..^1];

                    if (string.IsNullOrWhiteSpace(text) || text.IndexOfAny(['\r', '\n', '\t']) >= 0)
                        return null;

                    return text.Trim();
                }
                catch (ExternalException)
                {
                    // The source app may still have the clipboard open.
                }
            }

            return null;
        }

        [DllImport("user32.dll")]
        private static extern uint GetClipboardSequenceNumber();

        [DllImport("user32.dll")]
        private static extern nint WindowFromPoint(Point point);

        [DllImport("user32.dll")]
        private static extern nint GetAncestor(nint window, uint flags);

        [DllImport("user32.dll")]
        private static extern nint GetForegroundWindow();
    }
}
