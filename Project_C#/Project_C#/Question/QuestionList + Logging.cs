using Project_C_.Answers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Questions
{
    public class QuestionList<TQuestion> : List<TQuestion> where TQuestion : Question
    {
        private readonly string _logFilePath;
        public string LogFilePath => _logFilePath;

        public QuestionList(string logFilePath)
        {
            _logFilePath = string.IsNullOrWhiteSpace(logFilePath) ? $"QuestionList_{Guid.NewGuid():N}.log" : logFilePath;

            if (!File.Exists(_logFilePath))
            {
                using var sw = new StreamWriter(_logFilePath, append: false);
                sw.WriteLine($"# Log for {typeof(TQuestion).Name} list");
                sw.WriteLine($"# Created at {DateTime.Now}");
                sw.WriteLine();
            }
        }

        public new void Add(TQuestion item)
        {
            base.Add(item);
            LogQuestion(item);
        }

        public new void AddRange(IEnumerable<TQuestion> items)
        {
            foreach (var q in items) Add(q);
        }

        private void LogQuestion(TQuestion q)
        {
            using var sw = new StreamWriter(_logFilePath, append: true);
            sw.WriteLine($"[{DateTime.Now}] Added Question: {q.Header} (Marks {q.Marks})");
            var oneLine = q.Body?.Replace(Environment.NewLine, " ") ?? "";
            if (!string.IsNullOrWhiteSpace(oneLine)) sw.WriteLine($"Body: {oneLine}");
            if (q.Answers?.Any() == true)
            {
                for (int i = 0; i < q.Answers.Count; i++)
                    sw.WriteLine($"  - {AnswerList.IndexToLabel(i)}) {q.Answers[i].Text} {(q.Answers[i].IsCorrect ? "(Correct)" : "")}");
            }
            sw.WriteLine(new string('-', 40));
        }

        public static QuestionList<TQuestion> LoadFromLog(string logFilePath)
        {
            var list = new QuestionList<TQuestion>(logFilePath);
            if (!File.Exists(logFilePath)) return list;

            using var reader = new StreamReader(logFilePath);
            string? line;
            string? currentHeader = null;
            int? currentMarks = null;
            string? currentBody = null;
            var currentAnswers = new AnswerList();

            while ((line = reader.ReadLine()) != null)
            {
                if (line.StartsWith("[") && line.Contains("Added Question:"))
                {
                    var parts = line.Split(':', 2);
                    if (parts.Length == 2)
                    {
                        var headerAndMarks = parts[1].Split("(Marks");
                        currentHeader = headerAndMarks[0].Trim();
                        var markPart = headerAndMarks.Length > 1 ? headerAndMarks[1] : "";
                        currentMarks = int.TryParse(new string(markPart.Where(char.IsDigit).ToArray()), out var m) ? m : null;
                    }
                }
                else if (line.StartsWith("Body:"))
                {
                    currentBody = line.Substring("Body: ".Length).Trim();
                }
                else if (line.StartsWith("  -"))
                {
                    var isCorrect = line.Contains("(Correct)");
                    var idxParen = line.IndexOf(") ");
                    var text = idxParen >= 0 ? line[(idxParen + 2)..] : line;
                    text = text.Replace("(Correct)", "").Trim();
                    currentAnswers.Add(new Answer(currentAnswers.Count + 1, text, isCorrect));
                }
                else if (line.StartsWith("----"))
                {
                    if (currentHeader != null && currentMarks.HasValue)
                    {
                        var question = Activator.CreateInstance(typeof(TQuestion), currentHeader, currentBody ?? "", currentMarks.Value, currentAnswers) as TQuestion;
                        if (question != null) list.Add(question);
                    }
                    currentHeader = null; currentMarks = null; currentBody = null; currentAnswers = new AnswerList();
                }
            }
            return list;
        }

        public override string ToString() => $"QuestionList<{typeof(TQuestion).Name}>[{Count}] -> {_logFilePath}";
    }
}
