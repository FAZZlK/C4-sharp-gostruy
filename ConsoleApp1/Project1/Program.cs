using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ласкаво просимо до бібліотеки!");
        Console.WriteLine("Оберіть номер твору:");
        Console.WriteLine("1. Тарас Шевченко — Заповіт");
        Console.WriteLine("2. Леся Українка — Contra spem spero!");
        Console.WriteLine("3. Іван Франко — Чого являєшся мені у сні?");
        Console.WriteLine("4. Власний короткий вірш");
        Console.WriteLine();

        Console.Write("Введіть номер: ");
        string numberString = Console.ReadLine();

        bool success = int.TryParse(numberString, out int number);

        if (!success)
        {
            Console.WriteLine("Ви ввели не число. До побачення!");
            return;
        }

        switch (number)
        {
            case 1:
                Console.WriteLine("Заповіт — Тарас Шевченко:");
                Console.WriteLine("Як умру, то поховайте\nМене на могилі...");
                break;

            case 2:
                Console.WriteLine("Contra spem spero — Леся Українка:");
                Console.WriteLine("Гетьте, думи, ви, хмари осінні!\nТо ж тепера весна золота!");
                break;

            case 3:
                Console.WriteLine("Іван Франко:");
                Console.WriteLine("Чого являєшся мені у сні?\nЧого звертаєш ти до мене очі?");
                break;

            case 4:
                Console.WriteLine("Мій вірш:");
                Console.WriteLine("Тихий вечір догорає,\nСвітло зіроньки ласкає.");
                break;

            default:
                Console.WriteLine("Невірний номер.");
                break;
        }

        Console.WriteLine("Дякую, що відвідали бібліотеку!");
    }

