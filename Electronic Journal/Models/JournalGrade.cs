using System;


namespace Electronic_Journal.Models
{
    public class JournalGrade
    {
        public int StudentId { get; set; }

        public int LessonId { get; set; }

        public decimal GradeValue { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}
