using Project_C_.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Questions
{
    public sealed class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion() : this("True/False", "", 1) { }
        public TrueFalseQuestion(string header, string body, int marks)
            : base(header, body, marks, new AnswerList { new Answer(1, "True"), new Answer(2, "False") }) { }

        public override void Display()
        {
            Console.WriteLine(ToString());
            Console.Write("Choose (A for True, B for False): ");
        }

        public override IEnumerable<int> ReadUserAnswerIndices()
        {
            while (true)
            {
                try
                {
                    var key = Console.ReadLine()?.Trim().ToUpperInvariant();
                    if (key is "A" or "TRUE") return new[] { 0 };
                    if (key is "B" or "FALSE") return new[] { 1 };
                    Console.Write("Invalid. Enter A or B: ");
                }
                catch (Exception ex)
                {
                    Console.Write($"Error: {ex.Message}. Enter A or B: ");
                }
            }
        }
    }
}
