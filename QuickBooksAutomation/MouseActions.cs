using System.Runtime.InteropServices;

namespace QuickBooksAutomation
{
    internal static class MouseActions
    {
        private const uint InputMouse = 0;
        private const uint LeftDown = 0x0002;
        private const uint LeftUp = 0x0004;

        public static bool TryClick(Point target) => SendClicks(target, doubleClick: false);

        public static bool TryDoubleClick(Point target) => SendClicks(target, doubleClick: true);

        private static bool SendClicks(Point target, bool doubleClick)
        {
            Input down = new() { Type = InputMouse, Mouse = new() { Flags = LeftDown } };
            Input up = new() { Type = InputMouse, Mouse = new() { Flags = LeftUp } };
            Input[] clicks = doubleClick ? [down, up, down, up] : [down, up];

            Cursor.Position = target;
            if (Cursor.Position != target)
                return false;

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
