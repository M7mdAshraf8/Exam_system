using Project_C_;
using Project_C_.Exam;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public enum ExamMode { Queued = 0, Starting = 1, Finished = 2 }
public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var (practice, final, students) = SampleFactory.BuildSample();

        practice.ModeChanged += (sender, e) => Console.WriteLine($"[Practice] Mode: {e.OldMode} -> {e.NewMode}");
        final.ModeChanged += (sender, e) => Console.WriteLine($"[Final] Mode: {e.OldMode} -> {e.NewMode}");

        Console.WriteLine("====================================");
        Console.WriteLine("      Examination System (Console)   ");
        Console.WriteLine("====================================");
        Console.WriteLine($"Subject: {practice.Subject}");
        Console.WriteLine("Select exam type:");
        Console.WriteLine("1) Practice Exam (shows correct answers)");
        Console.WriteLine("2) Final Exam (no solutions shown)");
        Console.Write("Your choice (1/2): ");

        var choice = Console.ReadLine()?.Trim();
        Exam selected = choice == "1" ? practice : final;

        Console.WriteLine($"\nYou selected: {selected.GetType().Name}\n");
        Console.WriteLine("Queuing exam...");
        Console.WriteLine(selected);

        Console.WriteLine("\n>>> Starting exam (students will be notified)...");
        selected.Start(students); 

        selected.ShowExam(interactive: true);

        selected.Finish();
        Console.WriteLine("\n>>> Exam finished.");
        Console.WriteLine(selected);

        Console.WriteLine("\nLogs:");
        Console.WriteLine($" - {practice.Questions.LogFilePath}");
        Console.WriteLine($" - {final.Questions.LogFilePath}");

        Console.WriteLine("\nPress ENTER to exit.");
        Console.ReadLine();
    }
}
