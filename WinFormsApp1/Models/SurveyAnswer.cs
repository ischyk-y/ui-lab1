namespace WinFormsApp1.Models
{
    public class SurveyAnswer
    {
        public SurveyAnswer(SurveyQuestion question, string value)
        {
            Question = question;
            Value = value;
        }

        public SurveyQuestion Question { get; }
        public string Value { get; set; }
    }
}
