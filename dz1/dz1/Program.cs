using System;

class Program
{
    static void Main()
    {
        string lastName = "Любницький";
        string firstName = "Ярослав";
        string middleName = "Михайлович";
        int age = 19;
        string group = "КН-23";
        bool wasOnLesson = true;

        Console.WriteLine(
            $"Hello World. Мене звати {lastName} {firstName} {middleName}. " +
            $"Мені {age} років. Я навчаюся в групі {group}. " +
            $"Я був на парі в цей четвер: {wasOnLesson}."
        );

        Console.ReadLine();
    }
}