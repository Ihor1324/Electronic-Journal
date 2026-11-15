using System;
using System.Collections.Generic;
using System.Text;

namespace Electronic_Journal.Models
{
    internal class Student
    {
        public int StudentId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public int GroupId { get; set; }

        public string GroupName { get; set; } = string.Empty;
    }
}
