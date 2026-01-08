using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RSoft.MacroPad.Infrastructure
{
    public class ModernTabControl : TabControl
    {
        public ModernTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DrawMode = TabDrawMode.OwnerDrawFixed;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(120, 40);
            BackColor = ModernTheme.Colors.BackgroundCard;
            Font = ModernTheme.Fonts.GetFont(9F);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Draw the tab control background
            using (SolidBrush brush = new SolidBrush(ModernTheme.Colors.BackgroundCard))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }

            // Draw each tab
            for (int i = 0; i < TabCount; i++)
            {
                DrawTab(e.Graphics, TabPages[i], i);
            }

            // Draw the tab page content area
            if (SelectedTab != null)
            {
                Rectangle contentRect = new Rectangle(
                    ClientRectangle.Left,
                    ItemSize.Height + 2,
                    ClientRectangle.Width,
                    ClientRectangle.Height - ItemSize.Height - 2
                );

                using (SolidBrush brush = new SolidBrush(ModernTheme.Colors.BackgroundCard))
                {
                    e.Graphics.FillRectangle(brush, contentRect);
                }
            }
        }

        private void DrawTab(Graphics g, TabPage tabPage, int index)
        {
            Rectangle tabRect = GetTabRect(index);
            bool isSelected = SelectedIndex == index;

            // Adjust tab rectangle for better appearance
            Rectangle drawRect = new Rectangle(
                tabRect.X + 2,
                tabRect.Y + 2,
                tabRect.Width - 4,
                tabRect.Height
            );

            // Determine colors based on selection state
            Color bgColor = isSelected ? ModernTheme.Colors.Primary : ModernTheme.Colors.Surface;
            Color textColor = isSelected ? ModernTheme.Colors.TextPrimary : ModernTheme.Colors.TextSecondary;

            // Draw tab background with rounded top corners
            using (GraphicsPath path = GetTabPath(drawRect))
            using (SolidBrush bgBrush = new SolidBrush(bgColor))
            {
                g.FillPath(bgBrush, path);
            }

            // Draw tab border for non-selected tabs
            if (!isSelected)
            {
                using (GraphicsPath path = GetTabPath(drawRect))
                using (Pen borderPen = new Pen(ModernTheme.Colors.Border, 1))
                {
                    g.DrawPath(borderPen, path);
                }
            }

            // Draw tab text
            using (SolidBrush textBrush = new SolidBrush(textColor))
            {
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(tabPage.Text, Font, textBrush, drawRect, sf);
            }
        }

        private GraphicsPath GetTabPath(Rectangle rect)
        {
            GraphicsPath path = new GraphicsPath();
            int radius = ModernTheme.BorderRadius.Small;
            int diameter = radius * 2;

            // Top-left corner
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            // Top-right corner
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            // Bottom-right (no rounding)
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            // Close the path
            path.CloseFigure();

            return path;
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }
    }
}
