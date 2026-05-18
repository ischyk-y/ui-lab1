using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.Controls
{
    public class ColorPickerPanel : Panel
    {
        private readonly string[] colorNames = { "Red", "Green", "Blue", "Yellow", "Black" };

        private readonly Color[] colors =
        {
            Color.Red,
            Color.Green,
            Color.Blue,
            Color.Yellow,
            Color.Black
        };

        public ColorPickerPanel()
        {
            BuildPalette();
        }

        public string SelectedColor { get; private set; } = string.Empty;

        public void SelectColor(string colorName)
        {
            SelectedColor = colorName;

            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                {
                    string tag = panel.Tag?.ToString() ?? string.Empty;
                    panel.BorderStyle = tag == colorName
                        ? BorderStyle.Fixed3D
                        : BorderStyle.None;
                }
            }
        }

        private void BuildPalette()
        {
            for (int i = 0; i < colorNames.Length; i++)
            {
                Panel colorBox = new Panel
                {
                    Size = new Size(50, 50),
                    Location = new Point(i * 70, 0),
                    BackColor = colors[i],
                    Tag = colorNames[i],
                    Cursor = Cursors.Hand
                };

                colorBox.Click += ColorBox_Click;
                Controls.Add(colorBox);
            }
        }

        private void ColorBox_Click(object? sender, System.EventArgs e)
        {
            if (sender is Panel panel)
                SelectColor(panel.Tag?.ToString() ?? string.Empty);
        }
    }
}
