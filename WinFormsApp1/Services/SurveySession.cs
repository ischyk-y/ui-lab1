using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    public class SurveySession
    {
        private readonly List<SurveyQuestion> questions;
        private readonly Dictionary<int, SurveyAnswer> answers = new Dictionary<int, SurveyAnswer>();

        public SurveySession(List<SurveyQuestion> questions)
        {
            this.questions = questions;
        }

        public int CurrentIndex { get; private set; }
        public int TotalQuestions => questions.Count;
        public bool IsFinished => CurrentIndex >= questions.Count;
        public SurveyQuestion CurrentQuestion => questions[CurrentIndex];
        public string ProgressText => $"{CurrentIndex + 1} / {TotalQuestions}";

        public string GetCurrentAnswer()
        {
            return answers.TryGetValue(CurrentIndex, out SurveyAnswer? answer)
                ? answer.Value
                : string.Empty;
        }

        public void SaveCurrentAnswer(string value)
        {
            answers[CurrentIndex] = new SurveyAnswer(CurrentQuestion, value);
        }

        public void MoveNext()
        {
            if (CurrentIndex < questions.Count)
                CurrentIndex++;
        }

        public void MoveBack()
        {
            if (CurrentIndex > 0)
                CurrentIndex--;
        }

        public string BuildResultText()
        {
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < questions.Count; i++)
            {
                string value = answers.TryGetValue(i, out SurveyAnswer? answer)
                    ? answer.Value
                    : string.Empty;

                builder.Append(questions[i].Text)
                    .Append(": ")
                    .Append(value)
                    .Append(Environment.NewLine);
            }

            return builder.ToString();
        }
    }
}
