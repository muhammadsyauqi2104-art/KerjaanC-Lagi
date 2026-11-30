using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace LatihanProyek1
{
    public class RoundedButton : Button
    {
        private int cornerRadius = 10;
        private Color normalBackColor;
        private bool normalBackColorSet;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius
        {
            get => cornerRadius;
            set { cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreatePath(ClientRectangle, cornerRadius);
            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillPath(brush, path);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            normalBackColor = BackColor;
            normalBackColorSet = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (Enabled) { Cursor = Cursors.Hand; if (!normalBackColorSet) normalBackColor = BackColor; BackColor = ControlPaint.Light(normalBackColor); Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (Enabled) { BackColor = normalBackColorSet ? normalBackColor : SystemColors.Control; Invalidate(); }
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using var path = CreatePath(new Rectangle(0, 0, Width, Height), cornerRadius);
            Region = new Region(path);
        }

        internal static GraphicsPath CreatePath(Rectangle bounds, int radius)
        {
            int r = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            if (r <= 0) { path.AddRectangle(bounds); return path; }
            path.AddArc(bounds.X, bounds.Y, r, r, 180, 90);
            path.AddArc(bounds.Right - r, bounds.Y, r, r, 270, 90);
            path.AddArc(bounds.Right - r, bounds.Bottom - r, r, r, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - r, r, r, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class SisiLengkungPanel : Panel
    {
        private int cornerRadius = 15;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius
        {
            get => cornerRadius;
            set { cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using var path = RoundedButton.CreatePath(new Rectangle(0, 0, Width, Height), cornerRadius);
            Region = new Region(path);
        }
    }
}
