using Project_C_.Answers;
using Project_C_.Exam;
using Project_C_.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_
{
    public static class SampleFactory
    {
        public static (PracticeExam practice, FinalExam final, List<Student> students) BuildSample()
        {
            var subject = new Subject(101, "OOP & C#", "Dr. Dina", "Exams on core OOP pillars");

            var practice = new PracticeExam(subject, TimeSpan.FromMinutes(30), "practice_questions.log");
            var final = new FinalExam(subject, TimeSpan.FromMinutes(45), "final_questions.log");

            var tf = new TrueFalseQuestion("OOP supports inheritance", "C# supports single inheritance for classes.", 2);
            tf.Answers[0].IsCorrect = true;

            var one = new ChooseOneQuestion(
                "Which symbol is used to inherit in C#?",
                "Pick the correct representation.",
                3,
                new AnswerList
                {
                new Answer(10,"extends"),
                new Answer(11,":", true),
                new Answer(12,"inherit"),
                new Answer(13,"base")
                });

            var all = new ChooseAllQuestion(
                "Select all OOP pillars",
                "",
                5,
                new AnswerList
                {
                new Answer(20,"Encapsulation", true),
                new Answer(21,"Polymorphism", true),
                new Answer(22,"Abstraction", true),
                new Answer(23,"Virtualization"),
                new Answer(24,"Inheritance", true)
                });


            practice.AddQuestion(tf);
            practice.AddQuestion(one);
            practice.AddQuestion(all);

            final.AddQuestion((Question)tf.Clone());
            final.AddQuestion((Question)one.Clone());
            final.AddQuestion((Question)all.Clone());

            var students = new List<Student>
        {
            new Student(1, "Ahmed Ali"),
            new Student(2, "Sara Hussein"),
            new Student(3, "Mohamed Ashraf")
        };

            return (practice, final, students);
        }
    }
}
