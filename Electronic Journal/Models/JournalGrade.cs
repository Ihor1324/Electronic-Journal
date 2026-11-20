using System;

namespace Electronic_Journal.Models
{
    public class JournalGrade
    {
        public int StudentId { get; set; }

        public int DisciplineId { get; set; }

        public DateTime GradeDate { get; set; }

        public decimal GradeValue { get; set; }
    }
}