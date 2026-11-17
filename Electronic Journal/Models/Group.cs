using System;
using System.Collections.Generic;
using System.Text;

namespace Electronic_Journal.Models
{
    internal class Group
    {
        public int GroupId { get; set; }

        public string GroupNumber { get; set; } = string.Empty;

        public string GroupName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public int StudentCount { get; set; }
    }
}