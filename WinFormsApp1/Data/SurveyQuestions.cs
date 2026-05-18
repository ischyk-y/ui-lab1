using System.Collections.Generic;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data
{
    public static class SurveyQuestions
    {
        public static List<SurveyQuestion> Create()
        {
            return new List<SurveyQuestion>
            {
                new SurveyQuestion("Як вас звати?", QuestionType.Text, "Введіть ім'я..."),
                new SurveyQuestion("Скільки вам років?", QuestionType.Age, "Введіть вік..."),
                new SurveyQuestion("Оберіть улюблений колір:", QuestionType.Color)
            };
        }
    }
}
