using P01_StudentSystem.Data;
using P01_StudentSystem.Models;

namespace P01_StudentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new StudentSystemContext();
            Seed(context);
            Console.WriteLine("Database seeded successfully.");
        }

        static void Seed(StudentSystemContext context)
        {
            if (context.Students.Any())
                return;

            var student1 = new Student
            {
                Name = "Ahmed Ali",
                PhoneNumber = "0101234567",
                RegisteredOn = DateTime.Now,
                Birthday = new DateTime(2002, 5, 14)
            };

            var student2 = new Student
            {
                Name = "Sara Hassan",
                PhoneNumber = "0119876543",
                RegisteredOn = DateTime.Now
            };

            var course1 = new Course
            {
                Name = "EF Core Fundamentals",
                Description = "Code First and Migrations",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(2),
                Price = 1500m
            };

            var course2 = new Course
            {
                Name = "ASP.NET Core Web API",
                Description = "Building RESTful APIs",
                StartDate = DateTime.Now.AddDays(7),
                EndDate = DateTime.Now.AddMonths(3),
                Price = 2000m
            };

            var resource1 = new Resource
            {
                Name = "EF Core Slides",
                Url = "https://example.com/ef-slides",
                ResourceType = ResourceType.Presentation,
                Course = course1
            };

            var resource2 = new Resource
            {
                Name = "Migrations Video",
                Url = "https://example.com/migrations-video",
                ResourceType = ResourceType.Video,
                Course = course1
            };

            var homework1 = new Homework
            {
                Content = "files/hw1.pdf",
                ContentType = ContentType.Pdf,
                SubmissionTime = DateTime.Now,
                Student = student1,
                Course = course1
            };

            var homework2 = new Homework
            {
                Content = "files/hw2.zip",
                ContentType = ContentType.Zip,
                SubmissionTime = DateTime.Now,
                Student = student2,
                Course = course2
            };

            var enrollment1 = new StudentCourse { Student = student1, Course = course1 };
            var enrollment2 = new StudentCourse { Student = student2, Course = course2 };

            context.Students.AddRange(student1, student2);
            context.Courses.AddRange(course1, course2);
            context.Resources.AddRange(resource1, resource2);
            context.HomeworkSubmissions.AddRange(homework1, homework2);
            context.StudentCourses.AddRange(enrollment1, enrollment2);

            context.SaveChanges();
        }
    }
}
