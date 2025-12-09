using System;

interface IInfo
{
    void ShowInfo();
}

class Animal : IInfo
{
    public string Name { get; set; }
    protected int Age { get; set; }
    private string Secret = "Прихований текст";

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void MakeSound()
    {
        Console.WriteLine("Тварина видає звук.");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Ім'я: {Name}, Вік: {Age}");
    }
}

class Dog : Animal
{
    public Dog(string name, int age) : base(name, age) { }

    public override void MakeSound()
    {
        Console.WriteLine("Гав-гав!");
    }
}

class Cat : Animal
{
    public Cat(string name, int age) : base(name, age) { }

    public override void MakeSound()
    {
        Console.WriteLine("Мяу-мяу!");
    }
}

class Program
{
    static void Main()
    {
        Dog d = new Dog("Рекс", 3);
        Cat c = new Cat("Мурчик", 2);

        d.ShowInfo();
        d.MakeSound();

        c.ShowInfo();
        c.MakeSound();
    }
}