using System.Runtime.InteropServices;

namespace QuickBooksAutomation
{
    internal static class NameSource
    {
        private const uint RootWindow = 2; // GA_ROOT

        public static async Task<string?> CopyTextAsync(Point center, CancellationToken token)
        {
            nint source = GetAncestor(WindowFromPoint(center), RootWindow);
            if (source == 0 || !MouseActions.TryDoubleClick(center))
                return null;

            // Give the clicked app time to focus and select the text.
            await Task.Delay(200, token);
            return await CopySelectionAsync(source, token);
        }

        internal static async Task<string?> CopySelectionAsync(nint source, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (GetForegroundWindow() != source)
                return null;

            SendKeys.SendWait("^a");
            token.ThrowIfCancellationRequested();
            if (GetForegroundWindow() != source)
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
                    string text = Clipboard.GetText().Trim();
                    if (text.Length == 0)
                        continue;

                    // Reject selections spanning multiple rows or cells.
                    if (text.IndexOfAny(['\r', '\n', '\t']) >= 0)
                        return null;

                    return text;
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
