using System;
using System.Collections.Generic;

class Repository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public void Remove(T item)
    {
        items.Remove(item);
    }

    public List<T> GetAll()
    {
        return items;
    }
}

class Book
{
    public string Title { get; set; }
    public int Year { get; set; }

    public Book(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public override string ToString()
    {
        return $"{Title} ({Year})";
    }
}

class User
{
    public string Name { get; set; }
    public int Age { get; set; }

    public User(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name}, {Age} років";
    }
}

class Program
{
    static void Main()
    {
        var bookRepo = new Repository<Book>();
        bookRepo.Add(new Book("Гаррі Поттер", 1997));
        bookRepo.Add(new Book("Місто", 1928));

        var userRepo = new Repository<User>();
        userRepo.Add(new User("Андрій", 39));
        userRepo.Add(new User("Марія", 22));

        Console.WriteLine("Книги:");
        foreach (var b in bookRepo.GetAll())
            Console.WriteLine(b);

        Console.WriteLine();

        Console.WriteLine("Користувачі:");
        foreach (var u in userRepo.GetAll())
            Console.WriteLine(u);
    }
}