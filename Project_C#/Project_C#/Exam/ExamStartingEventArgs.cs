using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Exam
{
    public class ExamStartingEventArgs : EventArgs
    {
        public Subject Subject { get; }
        public TimeSpan Time { get; }
        public DateTime StartTime { get; }

        public ExamStartingEventArgs(Subject subject, TimeSpan time, DateTime start)
        {
            Subject = subject;
            Time = time;
            StartTime = start;
        }
    }

}
