
using System;

namespace Electronic_Journal.Models
{
    public class JournalLesson
    {
        public int LessonId { get; set; }

        public int DisciplineId { get; set; }

        public int GroupId { get; set; }

        public int LessonTypeId { get; set; }

        public int LessonNumber { get; set; }

        public string LessonTopic { get; set; } = string.Empty;

        public string LessonType { get; set; } = string.Empty;

        // Тимчасово залишаємо для сумісності зі старим кодом
        public int ScheduleId { get; set; }

        public DateTime LessonDate { get; set; }
    }
}
