using System;
using System.Collections.Generic;
using System.Linq;
using LINQPractice.Models;

namespace LINQPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Abhishek",        Age = 20, Faculty = "DLS", Marks = 78, IsActive = true,  EnrolledDate = DateTime.Now.AddYears(-1) },
                new Student { Id = 2, Name = "Ravi",            Age = 22, Faculty = "IT", Marks = 85, IsActive = true,  EnrolledDate = DateTime.Now.AddYears(-2) },
                new Student { Id = 3, Name = "Sandip",          Age = 19, Faculty = "DLS", Marks = 65, IsActive = false, EnrolledDate = null },
                new Student { Id = 4, Name = "Suman",           Age = 21, Faculty = "BBA",Marks = 90, IsActive = true,  EnrolledDate = DateTime.Now.AddMonths(-6) },
                new Student { Id = 5, Name = "Hari",            Age = 23, Faculty = "IT", Marks = 55, IsActive = false, EnrolledDate = DateTime.Now.AddYears(-3) },
                new Student { Id = 6, Name = "Prakash",         Age = 20, Faculty = "DLS", Marks = 88, IsActive = true,  EnrolledDate = DateTime.Now.AddYears(-1) },
                new Student { Id = 7, Name = "Ravi",            Age = 24, Faculty = "BBA",Marks = 72, IsActive = true,  EnrolledDate = null },
                new Student { Id = 8, Name = "Manisha",         Age = 18, Faculty = "DLS", Marks = 95, IsActive = true,  EnrolledDate = DateTime.Now.AddMonths(-3) },
                new Student { Id = 9, Name = "Kiran",           Age = 22, Faculty = "IT", Marks = 60, IsActive = false, EnrolledDate = DateTime.Now.AddYears(-2) },
                new Student { Id = 10,Name = "Jyoti",           Age = 21, Faculty = "DLS", Marks = 82, IsActive = true,  EnrolledDate = DateTime.Now.AddMonths(-8) }
            };

            Console.WriteLine(" Active students with Marks >= 85 ");
            var topActiveStudents = students
                .Where(s => s.IsActive && s.Marks >= 85)
                .ToList();
            foreach (var s in topActiveStudents)
            {
                Console.WriteLine($"{s.Name} - Marks: {s.Marks}, Active: {s.IsActive}");
            }

            Console.WriteLine("\n Students from DLS faculty");
            var DLSStudents = students
                .Where(s => s.Faculty == "DLS")
                .ToList();
            foreach (var s in DLSStudents)
            {
                Console.WriteLine($"{s.Name} - Faculty: {s.Faculty}");
            }

            Console.WriteLine("\n Inactive OR low-scoring students ");
            var inactiveOrLow = students
                .Where(s => !s.IsActive || s.Marks < 60)
                .ToList();
            foreach (var s in inactiveOrLow)
            {
                Console.WriteLine($"{s.Name} - Marks: {s.Marks}, Active: {s.IsActive}");
            }

            Console.WriteLine("\n Students older than 15 and enrolled ");
            var olderAndEnrolled = students
                .Where(s => s.Age > 15 && s.EnrolledDate.HasValue)
                .ToList();
            foreach (var s in olderAndEnrolled)
            {
                Console.WriteLine($"{s.Name} - Age: {s.Age}, EnrolledDate: {s.EnrolledDate?.ToShortDateString()}");
            }

            Console.WriteLine("\n Top 5 students by Marks ");
            var top3Students = students
                .OrderByDescending(s => s.Marks)
                .Take(3)
                .ToList();
            foreach (var s in top3Students)
            {
                Console.WriteLine($"{s.Name} - Marks: {s.Marks}");
            }

            Console.ReadLine();
        }
    }
}
    
