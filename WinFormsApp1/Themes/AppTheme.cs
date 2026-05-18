using System.Drawing;

namespace WinFormsApp1.Themes
{
    public class AppTheme
    {
        public AppTheme(Color formBackColor, Color questionColor, Color progressColor)
        {
            FormBackColor = formBackColor;
            QuestionColor = questionColor;
            ProgressColor = progressColor;
        }

        public Color FormBackColor { get; }
        public Color QuestionColor { get; }
        public Color ProgressColor { get; }
    }
}
