using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RSoft.MacroPad.Infrastructure
{
    public class ModernGroupBox : GroupBox
    {
        public ModernGroupBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = ModernTheme.Colors.BackgroundCard;
            ForeColor = ModernTheme.Colors.TextPrimary;
            Font = ModernTheme.Fonts.GetHeadingFont(10F);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Measure the text
            SizeF textSize = e.Graphics.MeasureString(Text, Font);
            int textWidth = (int)textSize.Width + 20;
            int textHeight = (int)textSize.Height;

            // Draw the rounded rectangle border
            Rectangle borderRect = new Rectangle(0, textHeight / 2, Width - 1, Height - textHeight / 2 - 1);
            using (GraphicsPath path = ModernTheme.GetRoundedRectanglePath(borderRect, ModernTheme.BorderRadius.Medium))
            using (Pen borderPen = new Pen(ModernTheme.Colors.Border, 2))
            using (SolidBrush bgBrush = new SolidBrush(BackColor))
            {
                // Fill background
                e.Graphics.FillPath(bgBrush, path);

                // Draw border
                e.Graphics.DrawPath(borderPen, path);
            }

            // Draw text background
            Rectangle textBackRect = new Rectangle(ModernTheme.Spacing.Medium, 0, textWidth, textHeight);
            using (SolidBrush textBgBrush = new SolidBrush(ModernTheme.Colors.BackgroundCard))
            {
                e.Graphics.FillRectangle(textBgBrush, textBackRect);
            }

            // Draw the text
            using (SolidBrush textBrush = new SolidBrush(ForeColor))
            {
                e.Graphics.DrawString(Text, Font, textBrush, ModernTheme.Spacing.Medium + 10, 0);
            }
        }
    }
}
