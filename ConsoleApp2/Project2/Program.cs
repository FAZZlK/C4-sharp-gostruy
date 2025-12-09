using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> items = new List<string>();
        items.Add("Apple");
        items.Add("Orange");
        items.Add("Banana");

        Console.WriteLine("Поточний список:");
        foreach (var item in items)
            Console.WriteLine(item);

        Console.WriteLine();
        Console.Write("Введіть елемент для пошуку: ");
        string input = Console.ReadLine();

        try
        {
            if (items.Contains(input))
                Console.WriteLine("Елемент знайдено.");
            else
                Console.WriteLine("Елемент не знайдено.");

            Console.Write("Введіть елемент для видалення: ");
            string remove = Console.ReadLine();

            bool removed = items.Remove(remove);
            if (removed)
                Console.WriteLine("Елемент видалено.");
            else
                Console.WriteLine("Не вдалося видалити.");

            Console.Write("Введіть новий елемент для додавання: ");
            string newItem = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newItem))
                throw new Exception("Порожній рядок не можна додати.");

            items.Add(newItem);

            Console.WriteLine("Оновлений список:");
            foreach (var item in items)
                Console.WriteLine(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Сталася помилка: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Роботу програми завершено.");
        }
    }
}