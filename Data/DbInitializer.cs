using StudentResults.Models;

namespace StudentResults.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Students.Any()) return;

            var students = new List<Student>
            {
                new Student{FullName="Alice Johnson", RollNumber="S101", Email="alice@example.com", DateOfBirth = new DateTime(2003,1,1)},
                new Student{FullName="Bob Kumar", RollNumber="S102", Email="bob@example.com", DateOfBirth = new DateTime(2002,5,5)}
            };
            context.Students.AddRange(students);
            context.SaveChanges();

            var results = new List<Result>
            {
                new Result{StudentId = students[0].Id, CourseId = 1, Marks = 92},
                new Result{StudentId = students[0].Id, CourseId = 3, Marks = 88},
                new Result{StudentId = students[1].Id, CourseId = 2, Marks = 75}
            };
            context.Results.AddRange(results);
            context.SaveChanges();
        }
    }
}
