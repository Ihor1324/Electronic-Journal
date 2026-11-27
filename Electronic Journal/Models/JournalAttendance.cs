using System;
using System.Collections.Generic;
using System.Text;

namespace Electronic_Journal.Models
{
    public class JournalAttendance
    {
        public int StudentId { get; set; }

        public int LessonId { get; set; }

        public string AttendanceStatus { get; set; } = "";
    }
}

