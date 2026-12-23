using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateofBirth { get; set; }
        public string Fullname => $"{FirstName} {LastName}";
    }
}
