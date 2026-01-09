using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RSoft.MacroPad.Infrastructure
{
    public class ModernToolStripRenderer : ToolStripProfessionalRenderer
    {
        public ModernToolStripRenderer() : base(new ModernColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(ModernTheme.Colors.BackgroundCard))
            {
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected)
            {
                base.OnRenderMenuItemBackground(e);
                return;
            }

            Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
            rect.Inflate(-2, -2);

            using (SolidBrush brush = new SolidBrush(ModernTheme.Colors.Primary))
            using (GraphicsPath path = ModernTheme.GetRoundedRectanglePath(rect, ModernTheme.BorderRadius.Small))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
            }
        }

        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
            rect.Inflate(-3, -3);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (e.Item.Selected || e.Item.Pressed)
            {
                Color bgColor = e.Item.Pressed ? ModernTheme.Colors.PrimaryDark : ModernTheme.Colors.Primary;
                using (SolidBrush brush = new SolidBrush(bgColor))
                using (GraphicsPath path = ModernTheme.GetRoundedRectanglePath(rect, ModernTheme.BorderRadius.Small))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(ModernTheme.Colors.Surface))
                using (GraphicsPath path = ModernTheme.GetRoundedRectanglePath(rect, ModernTheme.BorderRadius.Small))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Selected ? ModernTheme.Colors.TextPrimary : ModernTheme.Colors.TextSecondary;
            e.TextFont = ModernTheme.Fonts.GetFont(9F, FontStyle.Regular);
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            if (e.Vertical)
            {
                Rectangle rect = new Rectangle(e.Item.Width / 2, 4, 1, e.Item.Height - 8);
                using (SolidBrush brush = new SolidBrush(ModernTheme.Colors.Border))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
            else
            {
                Rectangle rect = new Rectangle(4, e.Item.Height / 2, e.Item.Width - 8, 1);
                using (SolidBrush brush = new SolidBrush(ModernTheme.Colors.Border))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
        }

        protected override void OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs e)
        {
            // Don't render the sizing grip for a cleaner look
        }
    }

    public class ModernColorTable : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => ModernTheme.Colors.BackgroundCard;
        public override Color MenuStripGradientEnd => ModernTheme.Colors.BackgroundCard;
        public override Color ToolStripBorder => ModernTheme.Colors.Border;
        public override Color ToolStripDropDownBackground => ModernTheme.Colors.BackgroundCard;
        public override Color ToolStripGradientBegin => ModernTheme.Colors.BackgroundCard;
        public override Color ToolStripGradientEnd => ModernTheme.Colors.BackgroundCard;
        public override Color ToolStripGradientMiddle => ModernTheme.Colors.BackgroundCard;
        public override Color ImageMarginGradientBegin => ModernTheme.Colors.BackgroundLight;
        public override Color ImageMarginGradientEnd => ModernTheme.Colors.BackgroundLight;
        public override Color ImageMarginGradientMiddle => ModernTheme.Colors.BackgroundLight;
        public override Color MenuBorder => ModernTheme.Colors.Border;
        public override Color MenuItemBorder => ModernTheme.Colors.Primary;
        public override Color MenuItemSelected => ModernTheme.Colors.Primary;
        public override Color MenuItemSelectedGradientBegin => ModernTheme.Colors.Primary;
        public override Color MenuItemSelectedGradientEnd => ModernTheme.Colors.PrimaryDark;
        public override Color StatusStripGradientBegin => ModernTheme.Colors.BackgroundCard;
        public override Color StatusStripGradientEnd => ModernTheme.Colors.BackgroundCard;
        public override Color SeparatorDark => ModernTheme.Colors.Border;
        public override Color SeparatorLight => ModernTheme.Colors.BorderLight;
    }
}
