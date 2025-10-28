using StudentResults.Models;

namespace StudentResults.ViewModels
{
    public class ResultCreateViewModel
    {
        public Result Result { get; set; } = new Result();
        public List<Student> Students { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
    }
}
