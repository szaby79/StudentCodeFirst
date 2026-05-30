using System;

namespace StudentCodeFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new SchoolContext())
            {
                db.Database.EnsureCreated();

                var student = new Student
                {
                    StudentName = "John Smith"
                };

                db.Students.Add(student);
                db.SaveChanges();
            }

            Console.WriteLine("Student added.");
            Console.ReadLine();
        }
    }
}