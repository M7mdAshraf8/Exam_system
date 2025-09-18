using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Exam
{
    public sealed class FinalExam : Exam
    {
        public FinalExam(string logFilePath) : base(logFilePath) { }
        public FinalExam(Subject subject, TimeSpan time, string logFilePath) : base(subject, time, logFilePath) { }

        public override void ShowExam(bool interactive = true)
        {
            Console.WriteLine("=== Final Exam ===");
            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                Console.WriteLine($"\nQ{i + 1}:");
                q.Display();
                if (interactive) _ = q.ReadUserAnswerIndices();
            }
            Console.WriteLine("\n(Answers submitted. Solutions are not shown in a Final Exam.)");
        }
    }
}
