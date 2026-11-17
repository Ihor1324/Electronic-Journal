using System;
using System.Collections.Generic;
using System.Text;

namespace Electronic_Journal.Models
{
    internal class Discipline
    {
        public int DisciplineId { get; set; }
        public string DisciplineName { get; set; } = string.Empty;

        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;

        public int GroupId { get; set; }
        public string GroupNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
