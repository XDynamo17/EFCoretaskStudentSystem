using P01_StudentSystem.Data;
using P01_StudentSystem.Models;

namespace P01_StudentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentSystemContext db = new StudentSystemContext();
            SeedData(db);
            Console.WriteLine("Done");
        }

        static void SeedData(StudentSystemContext db)
        {
            if (db.Students.Any())
            {
                return;
            }

            Student s1 = new Student
            {
                Name = "Omar Khaled",
                PhoneNumber = "1234567890",
                RegisteredOn = new DateTime(2026, 10, 1),
                Birthday = new DateTime(2004, 3, 22)
            };

            Student s2 = new Student
            {
                Name = "Youssef Tarek",
                PhoneNumber = "0987654321",
                RegisteredOn = new DateTime(2026, 10, 5),
                Birthday = new DateTime(2003, 11, 8)
            };

            Course c1 = new Course
            {
                Name = "C# OOP",
                Description = "Classes, inheritance and polymorphism",
                StartDate = new DateTime(2026, 10, 10),
                EndDate = new DateTime(2026, 12, 10),
                Price = 1200
            };

            Course c2 = new Course
            {
                Name = "Database SQL",
                Description = "SQL queries and ERD design",
                StartDate = new DateTime(2026, 10, 15),
                EndDate = new DateTime(2026, 12, 20),
                Price = 1000
            };

            Resource r1 = new Resource
            {
                Name = "Lecture 1 Video",
                Url = "https://youtube.com/watch?v=oop101",
                ResourceType = ResourceType.Video,
                Course = c1
            };

            Resource r2 = new Resource
            {
                Name = "SQL Sheet",
                Url = "https://drive.google.com/file/sql-notes",
                ResourceType = ResourceType.Document,
                Course = c2
            };

            Homework h1 = new Homework
            {
                Content = "C:/homeworks/oop_task1.pdf",
                ContentType = ContentType.Pdf,
                SubmissionTime = new DateTime(2026, 10, 20),
                Student = s1,
                Course = c1
            };

            Homework h2 = new Homework
            {
                Content = "C:/homeworks/sql_task.zip",
                ContentType = ContentType.Zip,
                SubmissionTime = new DateTime(2026, 10, 25),
                Student = s2,
                Course = c2
            };

            StudentCourse sc1 = new StudentCourse
            {
                Student = s1,
                Course = c1
            };

            StudentCourse sc2 = new StudentCourse
            {
                Student = s2,
                Course = c2
            };

            db.Students.Add(s1);
            db.Students.Add(s2);
            db.Courses.Add(c1);
            db.Courses.Add(c2);
            db.Resources.Add(r1);
            db.Resources.Add(r2);
            db.HomeworkSubmissions.Add(h1);
            db.HomeworkSubmissions.Add(h2);
            db.StudentCourses.Add(sc1);
            db.StudentCourses.Add(sc2);

            db.SaveChanges();
        }
    }
}
