using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    public static class AnswerValidator
    {
        public static bool Validate(SurveyQuestion question, string answer, out string error)
        {
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(answer))
            {
                error = "Заповніть поле!";
                return false;
            }

            if (question.Type == QuestionType.Age && !int.TryParse(answer, out _))
            {
                error = "Вік має бути числом!";
                return false;
            }

            return true;
        }

        public static void AllowOnlyDigits(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
                e.Handled = true;
        }
    }
}
