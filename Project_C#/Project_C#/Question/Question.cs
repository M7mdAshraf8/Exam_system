using Project_C_.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Questions
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList Answers { get; set; }

        protected Question() : this("Question", "", 1, new AnswerList()) { }
        protected Question(string header) : this(header, "", 1, new AnswerList()) { }
        protected Question(string header, string body, int marks) : this(header, body, marks, new AnswerList()) { }
        protected Question(string header, string body, int marks, AnswerList answers)
        {
            Header = header;
            Body = body;
            Marks = marks;
            Answers = answers;
        }

        public abstract void Display(); 
        public abstract IEnumerable<int> ReadUserAnswerIndices(); 

        public virtual object Clone()
        {
            var copy = (Question)MemberwiseClone();
            copy.Answers = (AnswerList)Answers.Clone();
            return copy;
        }

        public int CompareTo(Question? other) => other is null ? 1 : Marks.CompareTo(other.Marks);

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"[{GetType().Name}] {Header}  (Marks: {Marks})");
            if (!string.IsNullOrWhiteSpace(Body)) sb.AppendLine(Body);
            if (Answers?.Any() == true)
            {
                for (int i = 0; i < Answers.Count; i++)
                    sb.AppendLine($"  {AnswerList.IndexToLabel(i)}) {Answers[i].Text}");
            }
            return sb.ToString();
        }

        public override int GetHashCode() => HashCode.Combine(Id);
        public override bool Equals(object? obj) => obj is Question q && q.Id == Id;
    }
}
