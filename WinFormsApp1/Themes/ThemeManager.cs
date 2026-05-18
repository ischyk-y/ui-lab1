using System.Drawing;

namespace WinFormsApp1.Themes
{
    public class ThemeManager
    {
        public bool IsDarkMode { get; private set; }

        public AppTheme CurrentTheme => IsDarkMode ? DarkTheme : LightTheme;

        private static AppTheme LightTheme => new AppTheme(
            Color.White,
            Color.Black,
            Color.Gray
        );

        private static AppTheme DarkTheme => new AppTheme(
            Color.FromArgb(30, 30, 30),
            Color.White,
            Color.LightGray
        );

        public void Toggle()
        {
            IsDarkMode = !IsDarkMode;
        }
    }
}
