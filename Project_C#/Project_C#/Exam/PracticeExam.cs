using Project_C_.Answers;
using Project_C_.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Exam
{
    public sealed class PracticeExam : Exam
    {
        public PracticeExam(string logFilePath) : base(logFilePath) { }
        public PracticeExam(Subject subject, TimeSpan time, string logFilePath) : base(subject, time, logFilePath) { }

        private readonly Dictionary<Question, IEnumerable<int>> _userAnswers = new();

        public override void ShowExam(bool interactive = true)
        {
            Console.WriteLine("=== Practice Exam ===");
            int totalMarks = Questions.Sum(q => q.Marks);
            int score = 0;

            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                Console.WriteLine($"\nQ{i + 1}:");
                q.Display();

                var user = interactive ? q.ReadUserAnswerIndices() : Enumerable.Empty<int>();
                _userAnswers[q] = user;

                if (interactive && new HashSet<int>(user).SetEquals(QuestionAnswerKey[q]))
                    score += q.Marks;

                var correct = string.Join(", ", QuestionAnswerKey[q].Select(AnswerList.IndexToLabel));
                var yours = string.Join(", ", user.Select(AnswerList.IndexToLabel));
                Console.WriteLine($"Correct: {correct}");
                if (interactive) Console.WriteLine($"Your   : {yours}");
            }

            if (interactive)
                Console.WriteLine($"\nYour Score: {score}/{totalMarks} ({score * 100.0 / totalMarks:F1}%)");
        }

        public void AddQuestion(TrueFalseQuestion q) => base.AddQuestion(q);
        public void AddQuestion(ChooseOneQuestion q) => base.AddQuestion(q);
        public void AddQuestion(ChooseAllQuestion q) => base.AddQuestion(q);
    }
}
