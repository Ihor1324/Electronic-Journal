using System;

namespace Electronic_Journal.Models
{
    public class JournalLesson
    {
        public int ScheduleId { get; set; }

        public DateTime LessonDate { get; set; }

        public string LessonTopic { get; set; } = string.Empty;

        public string LessonType { get; set; } = string.Empty;
    }
}