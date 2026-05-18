using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int index = 0;

        string[] questions =
        {
            "Як вас звати?",
            "Скільки вам років?",
            "Оберіть улюблений колір:"
        };

        string answers = "";
        string selectedColor = "";
        bool darkMode = false;

        public Form1()
        {
            InitializeComponent();
            LoadQuestion();
        }

        private void LoadQuestion()
        {
            lblProgress.Text = $"{index + 1} / {questions.Length}";
            lblQuestion.Text = questions[index];

            txtAnswer.Visible = false;
            colorPanel.Visible = false;

            txtAnswer.Text = "";

            if (index == 0)
            {
                txtAnswer.Visible = true;
                txtAnswer.PlaceholderText = "Введіть ім'я...";
                txtAnswer.Focus();
            }
            else if (index == 1)
            {
                txtAnswer.Visible = true;
                txtAnswer.PlaceholderText = "Введіть вік...";
                txtAnswer.Focus();
            }
            else if (index == 2)
            {
                colorPanel.Visible = true;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string answer = GetAnswer();

            if (string.IsNullOrWhiteSpace(answer))
            {
                MessageBox.Show("Заповніть поле!");
                return;
            }

            answers += questions[index] + ": " + answer + Environment.NewLine;

            index++;

            if (index < questions.Length)
                LoadQuestion();
            else
                Finish();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (index > 0)
                index--;

            LoadQuestion();
        }

        private string GetAnswer()
        {
            if (index == 2)
                return selectedColor;

            return txtAnswer.Text;
        }

        private void Color_Click(object sender, EventArgs e)
        {
            foreach (Control c in colorPanel.Controls)
            {
                if (c is Panel p)
                    p.BorderStyle = BorderStyle.None;
            }

            Panel clicked = sender as Panel;
            clicked.BorderStyle = BorderStyle.Fixed3D;

            selectedColor = clicked.Tag.ToString();
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            darkMode = !darkMode;

            if (darkMode)
            {
                this.BackColor = Color.FromArgb(30, 30, 30);
                lblQuestion.ForeColor = Color.White;
                lblProgress.ForeColor = Color.LightGray;
            }
            else
            {
                this.BackColor = Color.White;
                lblQuestion.ForeColor = Color.Black;
                lblProgress.ForeColor = Color.Gray;
            }
        }

        private void txtAnswer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (index == 1)
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
                    e.Handled = true;
            }
        }

        private void Finish()
        {
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "survey_result.txt"
            );

            File.WriteAllText(path, answers);

            MessageBox.Show("Готово!");

            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

            Application.Exit();
        }
    }
}
