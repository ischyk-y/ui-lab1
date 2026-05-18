using System;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Services;
using WinFormsApp1.Themes;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly SurveySession surveySession;
        private readonly ResultFileService resultFileService = new ResultFileService();
        private readonly ThemeManager themeManager = new ThemeManager();

        public Form1()
        {
            surveySession = new SurveySession(SurveyQuestions.Create());
            InitializeComponent();
            LoadQuestion();
            ApplyTheme();
        }

        private void LoadQuestion()
        {
            SurveyQuestion question = surveySession.CurrentQuestion;

            lblProgress.Text = surveySession.ProgressText;
            lblQuestion.Text = question.Text;

            txtAnswer.Visible = question.Type != QuestionType.Color;
            colorPanel.Visible = question.Type == QuestionType.Color;

            txtAnswer.Text = question.Type == QuestionType.Color
                ? string.Empty
                : surveySession.GetCurrentAnswer();

            txtAnswer.PlaceholderText = question.Placeholder;
            colorPanel.SelectColor(surveySession.GetCurrentAnswer());

            if (txtAnswer.Visible)
                txtAnswer.Focus();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string answer = GetAnswer();

            if (!AnswerValidator.Validate(surveySession.CurrentQuestion, answer, out string error))
            {
                MessageBox.Show(error);
                return;
            }

            surveySession.SaveCurrentAnswer(answer);
            surveySession.MoveNext();

            if (surveySession.IsFinished)
                Finish();
            else
                LoadQuestion();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            SaveCurrentInput();
            surveySession.MoveBack();
            LoadQuestion();
        }

        private string GetAnswer()
        {
            if (surveySession.CurrentQuestion.Type == QuestionType.Color)
                return colorPanel.SelectedColor;

            return txtAnswer.Text.Trim();
        }

        private void SaveCurrentInput()
        {
            string answer = GetAnswer();

            if (!string.IsNullOrWhiteSpace(answer))
                surveySession.SaveCurrentAnswer(answer);
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            themeManager.Toggle();
            ApplyTheme();
        }

        private void txtAnswer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (surveySession.CurrentQuestion.Type == QuestionType.Age)
                AnswerValidator.AllowOnlyDigits(e);
        }

        private void Finish()
        {
            string path = resultFileService.SaveToDesktop(surveySession.BuildResultText());

            MessageBox.Show("Готово!");

            resultFileService.Open(path);

            Application.Exit();
        }

        private void ApplyTheme()
        {
            AppTheme theme = themeManager.CurrentTheme;

            BackColor = theme.FormBackColor;
            lblQuestion.ForeColor = theme.QuestionColor;
            lblProgress.ForeColor = theme.ProgressColor;
        }
    }
}
