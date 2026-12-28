namespace QuickBooksAutomation
{
    internal sealed class CaptureOutline : Form
    {
        private const int Border = 4;
        private const int HeaderHeight = 18;
        private const int CornerSize = 12;
        private const int MinWidth = 24 + 2 * Border;
        private const int MinHeight = 12 + HeaderHeight + Border;

        private enum DragMode { None, Move, TopLeft, TopRight, BottomLeft, BottomRight }

        private bool showGrips;
        private DragMode drag;
        private Point startMouse;
        private Rectangle startBounds;

        // The title and border sit outside the click-through opening.
        private static Rectangle Opening(Rectangle bounds) => Rectangle.FromLTRB(
            bounds.Left + Border, bounds.Top + HeaderHeight,
            bounds.Right - Border, bounds.Bottom - Border);

        public Rectangle CaptureBounds => Opening(Bounds);

        public CaptureOutline(string title, Color color, Rectangle captureBounds)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            Text = title;
            BackColor = color;
            DoubleBuffered = true;
            ResizeRedraw = true;
            MinimumSize = new Size(MinWidth, MinHeight);
            Bounds = Rectangle.FromLTRB(
                captureBounds.Left - Border, captureBounds.Top - HeaderHeight,
                captureBounds.Right + Border, captureBounds.Bottom + Border);
            UpdateFrame();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateFrame();
        }

        private void UpdateFrame()
        {
            Rectangle opening = Opening(ClientRectangle);
            if (opening.Width <= 0 || opening.Height <= 0)
                return;

            var frame = new Region(ClientRectangle);
            frame.Exclude(opening);
            Region = frame;
        }

        private int GripWidth => Math.Min(CornerSize, ClientSize.Width / 3);
        private int GripHeight => Math.Min(CornerSize, ClientSize.Height / 3);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Paint directly on the form so the title also works as a drag handle.
            var header = new Rectangle(2, 0, ClientSize.Width - 4, HeaderHeight);
            const TextFormatFlags flags = TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

            string caption = header.Width < 50 ? Text.Replace(' ', '\n') : Text;
            for (int size = 10; size >= 6; size--)
            {
                using var font = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel);
                Size measured = TextRenderer.MeasureText(e.Graphics, caption, font, Size.Empty, flags);
                if (measured.Width > header.Width || measured.Height > header.Height)
                    continue;

                TextRenderer.DrawText(e.Graphics, caption, font, header, Color.White, flags);
                break;
            }

            if (!showGrips)
                return;

            // Draw corner marks entirely on the frame, outside the capture area.
            using var pen = new Pen(Color.White, 2);
            foreach (int x in new[] { 2, ClientSize.Width - 2 })
            foreach (int y in new[] { 2, ClientSize.Height - 2 })
            {
                int dx = x == 2 ? GripWidth - 3 : 3 - GripWidth;
                int dy = y == 2 ? GripHeight - 3 : 3 - GripHeight;
                e.Graphics.DrawLine(pen, x, y, x + dx, y);
                e.Graphics.DrawLine(pen, x, y, x, y + dy);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            showGrips = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            showGrips = false;
            Invalidate();
        }

        private DragMode HitTest(Point point)
        {
            bool left = point.X < GripWidth;
            bool right = point.X >= ClientSize.Width - GripWidth;
            bool top = point.Y < GripHeight;
            bool bottom = point.Y >= ClientSize.Height - GripHeight;

            if (left && top) return DragMode.TopLeft;
            if (right && top) return DragMode.TopRight;
            if (left && bottom) return DragMode.BottomLeft;
            if (right && bottom) return DragMode.BottomRight;
            return DragMode.Move;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left)
                return;

            drag = HitTest(e.Location);
            startBounds = Bounds;
            startMouse = PointToScreen(e.Location);
            Capture = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (drag == DragMode.None)
            {
                Cursor = HitTest(e.Location) switch
                {
                    DragMode.TopLeft or DragMode.BottomRight => Cursors.SizeNWSE,
                    DragMode.TopRight or DragMode.BottomLeft => Cursors.SizeNESW,
                    _ => Cursors.SizeAll
                };
                return;
            }

            // Work in screen coordinates because the form itself moves during a drag.
            Point mouse = PointToScreen(e.Location);
            int dx = mouse.X - startMouse.X;
            int dy = mouse.Y - startMouse.Y;
            if (drag == DragMode.Move)
            {
                Location = new Point(startBounds.X + dx, startBounds.Y + dy);
                return;
            }

            int left = startBounds.Left, right = startBounds.Right;
            int top = startBounds.Top, bottom = startBounds.Bottom;
            if (drag is DragMode.TopLeft or DragMode.BottomLeft)
                left = Math.Min(left + dx, right - MinWidth);
            else
                right = Math.Max(right + dx, left + MinWidth);

            if (drag is DragMode.TopLeft or DragMode.TopRight)
                top = Math.Min(top + dy, bottom - MinHeight);
            else
                bottom = Math.Max(bottom + dy, top + MinHeight);

            Bounds = Rectangle.FromLTRB(left, top, right, bottom);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                drag = DragMode.None;
                Capture = false;
            }
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture)
                drag = DragMode.None;
        }
    }
}
