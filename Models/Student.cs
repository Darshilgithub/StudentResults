using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // ✅ Needed for [Column]

namespace StudentResults.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string RollNumber { get; set; } = string.Empty;

        [EmailAddress, StringLength(100)]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "datetime")] // ✅ MySQL-compatible
        public DateTime? DateOfBirth { get; set; }

        // Navigation
       public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
