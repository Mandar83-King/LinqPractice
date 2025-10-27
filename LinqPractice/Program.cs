using System;
using System.Linq;
using System.Collections.Generic;

namespace LinqPractice
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public int Score { get; set; }
        public int ClassId { get; set; }
    }

    public class ClassRoom
    {
        public int Id { get; set; }
        public string ClassName { get; set; } = "";
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- Step 1: Sample Data ----------
            var students = new List<Student>
            {
                new() { Id = 1, Name = "Asha", Age = 20, Score = 85, ClassId = 1 },
                new() { Id = 2, Name = "Bala", Age = 22, Score = 92, ClassId = 1 },
                new() { Id = 3, Name = "Chin", Age = 21, Score = 85, ClassId = 2 },
                new() { Id = 4, Name = "Daya", Age = 20, Score = 70, ClassId = 2 },
                new() { Id = 5, Name = "Esha", Age = 22, Score = 92, ClassId = 3 },
                new() { Id = 6, Name = "Firo", Age = 23, Score = 60, ClassId = 3 }
            };

            var classes = new List<ClassRoom>
            {
                new() { Id = 1, ClassName = "Physics" },
                new() { Id = 2, ClassName = "Chemistry" },
                new() { Id = 3, ClassName = "Maths" }
            };

            // ---------- Step 2: OrderBy + ThenBy ----------
            Console.WriteLine("=== OrderBy + ThenBy ===");
            var orderedStudents = students
                .OrderBy(s => s.Score)
                .ThenBy(s => s.Name)
                .ToList();

            foreach (var s in orderedStudents)
                Console.WriteLine($"{s.Name} - Score: {s.Score}");

            // ---------- Step 3: GroupBy ----------
            Console.WriteLine("\n=== GroupBy (by Score) ===");
            var groupedByScore = students.GroupBy(s => s.Score);

            foreach (var group in groupedByScore)
            {
                Console.WriteLine($"Score: {group.Key} (Count: {group.Count()})");
                foreach (var s in group)
                    Console.WriteLine($"  {s.Name}");
            }

            // ---------- Step 4: Join ----------
            Console.WriteLine("\n=== Join (Students + Classes) ===");
            var joinResult = students.Join(
                classes,
                s => s.ClassId,
                c => c.Id,
                (s, c) => new { s.Name, s.Score, c.ClassName });

            foreach (var item in joinResult)
                Console.WriteLine($"{item.Name} ({item.ClassName}) - Score: {item.Score}");

            // ---------- Step 5: GroupJoin ----------
            Console.WriteLine("\n=== GroupJoin (Classes with Students) ===");
            var groupJoinResult = classes.GroupJoin(
                students,
                c => c.Id,
                s => s.ClassId,
                (c, studs) => new { c.ClassName, Students = studs });

            foreach (var g in groupJoinResult)
            {
                Console.WriteLine($"{g.ClassName}:");
                foreach (var s in g.Students)
                    Console.WriteLine($"  {s.Name} - {s.Score}");
            }

            // ---------- Step 6: Aggregates ----------
            Console.WriteLine("\n=== Aggregates ===");
            Console.WriteLine($"Total Score: {students.Sum(s => s.Score)}");
            Console.WriteLine($"Average Score: {students.Average(s => s.Score):F2}");
            Console.WriteLine($"Max Score: {students.Max(s => s.Score)}");
            Console.WriteLine($"Min Score: {students.Min(s => s.Score)}");

            // Custom Aggregate
            var allNames = students
                .Select(s => s.Name)
                .Aggregate((acc, name) => acc + ", " + name);

            Console.WriteLine($"\nConcatenated Names: {allNames}");

            // ---------- Step 7: Top Student per Class ----------
            Console.WriteLine("\n=== Top Student per Class ===");
            var topStudents = students
                .GroupBy(s => s.ClassId)
                .Select(g => new
                {
                    ClassId = g.Key,
                    TopStudent = g.OrderByDescending(x => x.Score).First()
                });

            foreach (var t in topStudents)
            {
                var className = classes.First(c => c.Id == t.ClassId).ClassName;
                Console.WriteLine($"{className} -> {t.TopStudent.Name} ({t.TopStudent.Score})");
            }

            Console.WriteLine("\n=== END OF PROGRAM ===");
            Console.ReadLine();
        }
    }
}
