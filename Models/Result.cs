using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentResults.Models
{
    public class Result
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [Required]
        public int CourseId { get; set; }

        [Range(0, 100)]
        public int Marks { get; set; }

        [NotMapped]
        public string Grade
        {
            get
            {
                if (Marks >= 90) return "A+";
                if (Marks >= 80) return "A";
                if (Marks >= 70) return "B+";
                if (Marks >= 60) return "B";
                if (Marks >= 50) return "C";
                return "F";
            }
        }

        // Navigation Properties
        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }
}
