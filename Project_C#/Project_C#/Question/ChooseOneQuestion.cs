using Project_C_.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Questions
{
    public sealed class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion() : base("Choose One") { }
        public ChooseOneQuestion(string header, string body, int marks, AnswerList answers) : base(header, body, marks, answers) { }

        public override void Display()
        {
            Console.WriteLine(ToString());
            Console.Write($"Choose one (A-{AnswerList.IndexToLabel(Answers.Count - 1)}): ");
        }

        public override IEnumerable<int> ReadUserAnswerIndices()
        {
            while (true)
            {
                try
                {
                    var key = Console.ReadLine()?.Trim().ToUpperInvariant();
                    if (!string.IsNullOrEmpty(key))
                    {
                        int idx = key[0] - 'A';
                        if (idx >= 0 && idx < Answers.Count) return new[] { idx };
                    }
                    Console.Write("Invalid. Try again: ");
                }
                catch (Exception ex)
                {
                    Console.Write($"Error: {ex.Message}. Try again: ");
                }
            }
        }
    }
}
