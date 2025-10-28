using System.ComponentModel.DataAnnotations;

namespace StudentResults.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;

        public int Credits { get; set; } = 3;

        public ICollection<Result>? Results { get; set; }
    }
}
