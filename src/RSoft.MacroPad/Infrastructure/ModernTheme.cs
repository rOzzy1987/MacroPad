using System.Drawing;
using System.Drawing.Drawing2D;

namespace RSoft.MacroPad.Infrastructure
{
    public static class ModernTheme
    {
        // 2026 Modern Color Palette - Deep Blue & Vibrant Accents
        public static class Colors
        {
            // Primary colors
            public static readonly Color Primary = Color.FromArgb(37, 99, 235);           // Modern blue
            public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);       // Darker blue
            public static readonly Color PrimaryLight = Color.FromArgb(96, 165, 250);     // Light blue

            // Background colors
            public static readonly Color Background = Color.FromArgb(15, 23, 42);          // Dark slate
            public static readonly Color BackgroundLight = Color.FromArgb(30, 41, 59);     // Lighter slate
            public static readonly Color BackgroundCard = Color.FromArgb(51, 65, 85);      // Card background

            // Surface colors
            public static readonly Color Surface = Color.FromArgb(71, 85, 105);            // Surface
            public static readonly Color SurfaceLight = Color.FromArgb(100, 116, 139);     // Light surface

            // Text colors
            public static readonly Color TextPrimary = Color.FromArgb(248, 250, 252);      // Almost white
            public static readonly Color TextSecondary = Color.FromArgb(203, 213, 225);    // Light gray
            public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);        // Muted gray

            // Accent colors
            public static readonly Color Success = Color.FromArgb(34, 197, 94);            // Green
            public static readonly Color Warning = Color.FromArgb(251, 146, 60);           // Orange
            public static readonly Color Error = Color.FromArgb(239, 68, 68);              // Red
            public static readonly Color Info = Color.FromArgb(14, 165, 233);              // Cyan

            // Border colors
            public static readonly Color Border = Color.FromArgb(71, 85, 105);
            public static readonly Color BorderLight = Color.FromArgb(100, 116, 139);

            // Hover states
            public static readonly Color HoverBackground = Color.FromArgb(51, 65, 85);
            public static readonly Color SelectedBackground = Color.FromArgb(37, 99, 235);
        }

        public static class Fonts
        {
            public static Font GetFont(float size = 9F, FontStyle style = FontStyle.Regular)
            {
                // Use Segoe UI for modern look (default Windows 10/11 font)
                return new Font("Segoe UI", size, style, GraphicsUnit.Point);
            }

            public static Font GetHeadingFont(float size = 12F)
            {
                return new Font("Segoe UI Semibold", size, FontStyle.Bold, GraphicsUnit.Point);
            }

            public static Font GetMonoFont(float size = 9F)
            {
                return new Font("Consolas", size, FontStyle.Regular, GraphicsUnit.Point);
            }
        }

        public static class Spacing
        {
            public const int XSmall = 4;
            public const int Small = 8;
            public const int Medium = 12;
            public const int Large = 16;
            public const int XLarge = 24;
        }

        public static class BorderRadius
        {
            public const int Small = 4;
            public const int Medium = 8;
            public const int Large = 12;
        }

        public static void ApplyModernStyle(Control control)
        {
            control.BackColor = Colors.Background;
            control.ForeColor = Colors.TextPrimary;
            control.Font = Fonts.GetFont();
        }

        public static GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
