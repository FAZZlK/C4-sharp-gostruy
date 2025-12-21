using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Grade { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Name = "Ivan", Age = 20, Grade = 85 },
            new Student { Name = "Olena", Age = 22, Grade = 92 },
            new Student { Name = "Petro", Age = 19, Grade = 74 },
            new Student { Name = "Anna", Age = 21, Grade = 88 }
        };

        var goodStudents = students.Where(s => s.Grade > 80);
        Console.WriteLine("Студенти з оцінкою більше 80:");
        foreach (var s in goodStudents)
        {
            Console.WriteLine(s.Name);
        }

        var sortedStudents = students.OrderBy(s => s.Grade);
        Console.WriteLine("\nСортування за оцінкою:");
        foreach (var s in sortedStudents)
        {
            Console.WriteLine(s.Name + " " + s.Grade);
        }

        var names = students.Select(s => s.Name);
        Console.WriteLine("\nІмена студентів:");
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }

        var firstAdult = students.First(s => s.Age >= 21);
        Console.WriteLine("\nПерший студент віком 21 або більше:");
        Console.WriteLine(firstAdult.Name);

        var studentWith100 = students.FirstOrDefault(s => s.Grade == 100);
        Console.WriteLine("\nСтудент з оцінкою 100:");
        if (studentWith100 == null)
        {
            Console.WriteLine("Не знайдено");
        }

        Console.ReadLine();
    }
}