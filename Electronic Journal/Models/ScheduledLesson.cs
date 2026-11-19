using System;
using System.Collections.Generic;
using System.Text;
using System;

namespace Electronic_Journal.Models
{
    public class ScheduledLesson
    {
        public int ScheduleId { get; set; }

        public DateTime LessonDate { get; set; }

        public string Time { get; set; } = string.Empty;

        public string DisciplineName { get; set; } = string.Empty;

        public string GroupNumber { get; set; } = string.Empty;

        public string LessonType { get; set; } = string.Empty;
    }
}