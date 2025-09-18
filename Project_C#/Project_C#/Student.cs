using Project_C_.Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_
{
    public class Student
    {
        public int Id { get; }
        public string Name { get; }

        public Student() : this(0, "Student") { }
        public Student(int id) : this(id, "Student") { }
        public Student(int id, string name) { Id = id; Name = name; }
        public void OnExamStarting(object? sender, ExamStartingEventArgs e)
        {
            Console.WriteLine($"[NOTIFY] {Name} → Exam for {e.Subject.Name} is starting at {e.StartTime:t}. Duration: {e.Time}. Good luck!");
        }

        public override string ToString() => $"{Name} (#{Id})";
    }
}
