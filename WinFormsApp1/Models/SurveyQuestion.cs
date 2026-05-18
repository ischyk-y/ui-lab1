namespace WinFormsApp1.Models
{
    public class SurveyQuestion
    {
        public SurveyQuestion(string text, QuestionType type, string placeholder = "")
        {
            Text = text;
            Type = type;
            Placeholder = placeholder;
        }

        public string Text { get; }
        public QuestionType Type { get; }
        public string Placeholder { get; }
    }
}
