using System;
using System.Collections.Generic;
using System.Text;

namespace Electronic_Journal.Models
{
    public class AuthenticatedUser
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public int? StudentId { get; set; }

        public int? TeacherId { get; set; }
    }
}
