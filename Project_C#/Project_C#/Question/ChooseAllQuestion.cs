using Project_C_.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Questions
{
    public sealed class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion() : base("Choose All that apply") { }
        public ChooseAllQuestion(string header, string body, int marks, AnswerList answers) : base(header, body, marks, answers) { }

        public override void Display()
        {
            Console.WriteLine(ToString());
            Console.WriteLine("Choose ALL correct options separated by spaces (e.g., A C D): ");
            Console.Write("Your choices: ");
        }

        public override IEnumerable<int> ReadUserAnswerIndices()
        {
            while (true)
            {
                try
                {
                    var raw = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";
                    var tokens = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (tokens.Length == 0) { Console.Write("Please enter at least one option: "); continue; }

                    var indices = new List<int>();
                    bool ok = true;
                    foreach (var t in tokens)
                    {
                        if (t.Length == 0) { ok = false; break; }
                        int idx = t[0] - 'A';
                        if (idx < 0 || idx >= Answers.Count) { ok = false; break; }
                        indices.Add(idx);
                    }
                    if (ok) return indices.Distinct().OrderBy(i => i);
                    Console.Write("Invalid input. Try again: ");
                }
                catch (Exception ex)
                {
                    Console.Write($"Error: {ex.Message}. Try again: ");
                }
            }
        }
    }
}
