using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace kiosk.UI
{
    internal static class UIPaint
    {
        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();

            if (d <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            var arc = new Rectangle(bounds.Location, new Size(d, d));

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Touch-friendly pill/rounded-rect button, hand-drawn with GDI+ so it actually
    /// renders rounded corners and a hover/press state (WinForms Button cannot do this natively).
    /// </summary>
    public class RoundedButton : Button
    {
        public int CornerRadius { get; set; } = 22;
        public Color HoverColor { get; set; } = Color.Empty;
        public Color PressedColor { get; set; } = Color.Empty;
        public Color BorderColor { get; set; } = Color.Empty;
        public int BorderThickness { get; set; } = 0;

        private bool _hover;
        private bool _pressed;

        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            BackColor = Color.FromArgb(235, 178, 60);
            ForeColor = Color.White;
        }

        private int EffectiveRadius() => Math.Max(0, Math.Min(CornerRadius, Math.Min(Width, Height) / 2));

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            var rect = new Rectangle(0, 0, Width, Height);
            using var path = UIPaint.RoundedRect(rect, EffectiveRadius());
            Region = new Region(path);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = EffectiveRadius();

            Color fill = BackColor;
            if (!Enabled) fill = Color.FromArgb(200, 200, 200);
            else if (_pressed && PressedColor != Color.Empty) fill = PressedColor;
            else if (_hover && HoverColor != Color.Empty) fill = HoverColor;

            using var path = UIPaint.RoundedRect(rect, radius);
            using var brush = new SolidBrush(fill);
            g.FillPath(brush, path);

            if (BorderThickness > 0 && BorderColor != Color.Empty)
            {
                using var pen = new Pen(BorderColor, BorderThickness);
                g.DrawPath(pen, path);
            }

            TextRenderer.DrawText(
                g, Text, Font, rect,
                Enabled ? ForeColor : Color.FromArgb(120, 120, 120),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>
    /// White (or any solid color) rounded "card" container used for menu items,
    /// status tiles, etc. Gives the kiosk a tile-based look instead of a raw grid.
    /// </summary>
    public class CardPanel : Panel
    {
        public int CornerRadius { get; set; } = 18;
        public Color BorderColor { get; set; } = Color.FromArgb(228, 219, 203);
        public int BorderThickness { get; set; } = 1;

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        private int EffectiveRadius() => Math.Max(0, Math.Min(CornerRadius, Math.Min(Width, Height) / 2));

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            var rect = new Rectangle(0, 0, Width, Height);
            using var path = UIPaint.RoundedRect(rect, EffectiveRadius());
            Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = EffectiveRadius();

            using var path = UIPaint.RoundedRect(rect, radius);
            using var brush = new SolidBrush(BackColor);
            g.FillPath(brush, path);

            if (BorderThickness > 0)
            {
                using var pen = new Pen(BorderColor, BorderThickness);
                g.DrawPath(pen, path);
            }
        }
    }

    /// <summary>
    /// Panel that paints a diagonal linear gradient background — used for the
    /// header/hero bars so the kiosk doesn't look like flat solid-color blocks.
    /// </summary>
    public class GradientPanel : Panel
    {
        public Color ColorTop { get; set; } = Color.FromArgb(46, 12, 92);
        public Color ColorBottom { get; set; } = Color.FromArgb(20, 2, 48);
        public LinearGradientMode Direction { get; set; } = LinearGradientMode.Vertical;

        public GradientPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var rect = new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height));
            using var brush = new LinearGradientBrush(rect, ColorTop, ColorBottom, Direction);
            e.Graphics.FillRectangle(brush, rect);
        }
    }
}
