using System;
using System.Collections.Generic;
using System.Text;


namespace Electronic_Journal.Models
{
    internal class Teacher
    {
        public int TeacherId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
