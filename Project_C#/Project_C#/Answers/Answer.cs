using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Answers
{
    public class Answer : ICloneable, IComparable<Answer>
    {
        public int Id { get; }
        public string Text { get; set; }
        public bool IsCorrect { get; set; }

        public Answer() : this(0, string.Empty, false) { }
        public Answer(int id) : this(id, string.Empty, false) { }
        public Answer(int id, string text) : this(id, text, false) { }
        public Answer(int id, string text, bool isCorrect)
        {
            Id = id;
            Text = text;
            IsCorrect = isCorrect;
        }

        public object Clone() => new Answer(Id, Text, IsCorrect);

        public int CompareTo(Answer? other) => other is null ? 1 : Id.CompareTo(other.Id);

        public override string ToString() => $"{(IsCorrect ? "[✔]" : "[ ]")} {Text}";
        public override bool Equals(object? obj) => obj is Answer a && a.Id == Id && a.Text == Text && a.IsCorrect == IsCorrect;
        public override int GetHashCode() => HashCode.Combine(Id, Text?.GetHashCode() ?? 0, IsCorrect);
    }

}
