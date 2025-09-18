using Project_C_.Questions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Exam
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        private ExamMode _mode;
        public event EventHandler<(ExamMode OldMode, ExamMode NewMode)>? ModeChanged;
        public event EventHandler<ExamStartingEventArgs>? ExamStarting;

        public Subject Subject { get; init; }
        public TimeSpan Time { get; init; }

        public QuestionList<Question> Questions { get; }
        public Dictionary<Question, List<int>> QuestionAnswerKey { get; } = new();
        public int NumberOfQuestions => Questions.Count;

        protected Exam(string logFilePath) : this(new Subject(0, "Unknown"), TimeSpan.FromMinutes(30), logFilePath) { }
        protected Exam(Subject subject, TimeSpan time, string logFilePath)
        {
            Subject = subject;
            Time = time;
            Questions = new QuestionList<Question>(logFilePath);
            _mode = ExamMode.Queued;
        }

        public void RegisterStudentsForNotification(IEnumerable<Student> students)
        {
            foreach (var s in students)
                ExamStarting += s.OnExamStarting;
        }

        public ExamMode Mode
        {
            get => _mode;
            set
            {
                if (_mode == value) return;
                var old = _mode;
                _mode = value;
                ModeChanged?.Invoke(this, (old, _mode));
                if (_mode == ExamMode.Starting)
                    ExamStarting?.Invoke(this, new ExamStartingEventArgs(Subject, Time, DateTime.Now));
            }
        }

        public void AddQuestion(Question q)
        {
            if (!q.Answers.Any(a => a.IsCorrect))
                throw new ArgumentException("Question must have at least one correct answer.");

            Questions.Add(q);
            var correct = q.Answers
                           .Select((ans, idx) => (ans, idx))
                           .Where(x => x.ans.IsCorrect)
                           .Select(x => x.idx)
                           .ToList();
            QuestionAnswerKey[q] = correct;
        }

        public void Start(IEnumerable<Student> students)
        {
            RegisterStudentsForNotification(students);
            Mode = ExamMode.Starting;
        }

        public void Finish() => Mode = ExamMode.Finished;

        public abstract void ShowExam(bool interactive = true);

        public virtual object Clone()
        {
            var clone = (Exam)MemberwiseClone();
            var newLog = Path.GetFileNameWithoutExtension(Questions.LogFilePath) + "_clone_" + Guid.NewGuid().ToString("N") + ".log";
            var newList = new QuestionList<Question>(newLog);
            var qClones = new List<Question>();

            foreach (var q in Questions)
            {
                var qCopy = (Question)q.Clone();
                qClones.Add(qCopy);
                newList.Add(qCopy);
            }

            var newKey = new Dictionary<Question, List<int>>();
            for (int i = 0; i < qClones.Count; i++)
            {
                var orig = Questions[i];
                var copyQ = qClones[i];
                newKey[copyQ] = new List<int>(QuestionAnswerKey[orig]);
            }

            clone.GetType().GetProperty(nameof(Questions))?.SetValue(clone, newList);
            clone.GetType().GetProperty(nameof(QuestionAnswerKey))?.SetValue(clone, newKey);

            clone.Mode = ExamMode.Queued;
            return clone;
        }

        public int CompareTo(Exam? other)
        {
            if (other is null) return 1;
            int t = Time.CompareTo(other.Time);
            return t != 0 ? t : NumberOfQuestions.CompareTo(other.NumberOfQuestions);
        }

        public override string ToString() => $"{GetType().Name} - {Subject.Name} | Time: {Time} | Questions: {NumberOfQuestions} | Mode: {Mode}";
        public override int GetHashCode() => HashCode.Combine(Subject, Time, NumberOfQuestions, (int)Mode);
        public override bool Equals(object? obj)
            => obj is Exam e && Subject.Equals(e.Subject) && Time.Equals(e.Time) && NumberOfQuestions == e.NumberOfQuestions && Mode == e.Mode;
    }
}
