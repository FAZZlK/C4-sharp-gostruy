using System;

class Student
{
    public string? Name { get; set; }
    public int? Age { get; set; }
    public double? Grade { get; set; }
}

class Program
{
    static void Main()
    {
        Student student = new Student();

        Console.WriteLine("До присвоєння значень:");
        Console.WriteLine("Ім'я: " + student.Name);
        Console.WriteLine("Вік: " + student.Age);
        Console.WriteLine("Оцінка: " + student.Grade);

        student.Name = "Ivan";
        student.Age = 20;
        student.Grade = 90.5;

        Console.WriteLine("\nПісля присвоєння значень:");
        Console.WriteLine("Ім'я: " + student.Name);
        Console.WriteLine("Вік: " + student.Age);
        Console.WriteLine("Оцінка: " + student.Grade);

        Console.ReadLine();
    }
}