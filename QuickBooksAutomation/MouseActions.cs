using System.Runtime.InteropServices;

namespace QuickBooksAutomation
{
    internal static class MouseActions
    {
        private const uint InputMouse = 0;
        private const uint LeftDown = 0x0002;
        private const uint LeftUp = 0x0004;

        public static bool TryMoveTo(Point target)
        {
            Cursor.Position = target;
            return Cursor.Position == target;
        }

        public static bool TryClick(Point target) => TryMoveTo(target) && SendClicks(doubleClick: false);

        public static bool TryDoubleClick(Point target) => TryMoveTo(target) && SendClicks(doubleClick: true);

        public static async Task<bool> TryExcelClickAsync(Point target, int moveToClickMs, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!TryMoveTo(target))
                return false;

            await Task.Delay(moveToClickMs, token);
            token.ThrowIfCancellationRequested();
            // A hand movement during the delay must not redirect the click.
            return Cursor.Position == target && SendClicks(doubleClick: false);
        }

        public static bool SendClicks(bool doubleClick)
        {
            Input down = new() { Type = InputMouse, Mouse = new() { Flags = LeftDown } };
            Input up = new() { Type = InputMouse, Mouse = new() { Flags = LeftUp } };
            Input[] clicks = doubleClick ? [down, up, down, up] : [down, up];

            // Submit the entire sequence in one call.
            return SendInput((uint)clicks.Length, clicks, Marshal.SizeOf<Input>()) == clicks.Length;
        }

        [DllImport("user32.dll")]
        private static extern uint SendInput(uint count, Input[] inputs, int size);

        // MOUSEINPUT is the largest member of the Windows INPUT union.
        [StructLayout(LayoutKind.Sequential)]
        private struct Input
        {
            public uint Type;
            public MouseInput Mouse;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MouseInput
        {
            public int X, Y;
            public uint MouseData, Flags, Time;
            public nuint ExtraInfo;
        }
    }
}
