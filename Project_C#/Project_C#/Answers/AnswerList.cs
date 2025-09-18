using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Answers
{
    public class AnswerList : List<Answer>, ICloneable
    {
        public AnswerList() : base() { }
        public AnswerList(IEnumerable<Answer> answers) : base(answers) { }

        public object Clone() => new AnswerList(this.Select(a => (Answer)a.Clone()));

        public override string ToString() => string.Join(Environment.NewLine, this.Select((a, i) => $"{IndexToLabel(i)}. {a.Text}"));

        public static string IndexToLabel(int index) => ((char)('A' + index)).ToString();
    }
}
