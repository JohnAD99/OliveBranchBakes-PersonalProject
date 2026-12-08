using System.Drawing;

namespace OOPProject.Forms
{
    // colors and fonts all in one spot
    public static class BakeryTheme
    {
        public static readonly Color Cream = Color.FromArgb(254, 252, 246);
        public static readonly Color OliveGreen = Color.FromArgb(85, 107, 47);
        public static readonly Color WarmBrown = Color.FromArgb(92, 64, 51);
        public static readonly Color HoneyGold = Color.FromArgb(218, 165, 32);
        public static readonly Color LightBeige = Color.FromArgb(245, 240, 230);

        // red only for allergy stuff
        public static readonly Color DangerAlert = Color.FromArgb(178, 34, 34);

        // big bold text for tablets
        public static readonly Font HeaderFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SubHeaderFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 11F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI", 11F, FontStyle.Bold);
    }
}
