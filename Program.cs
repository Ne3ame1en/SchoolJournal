using System;

class Program
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Шкільний журнал ===");
        Console.ResetColor();

        Console.Write("Введіть ім'я учня: ");
        string name = Console.ReadLine();

        Console.Write("Введіть оцінку з Математики: ");
        double math = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть оцінку з Української мови: ");
        double ukr = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть оцінку з Інформатики: ");
        double inf = double.Parse(Console.ReadLine() ?? "0");

        double average = Math.Round((math + ukr + inf) / 3, 2);

        Random rnd = new Random();
        int bonus = rnd.Next(1, 5);

        double finalMark = Math.Round(Math.Min(12, average + bonus * 0.1), 2);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== Результати ===");
        Console.ResetColor();

        Console.WriteLine($"Учень: {name}");
        Console.WriteLine($"Середній бал: {average}");
        Console.WriteLine($"Бонус (рандом): {bonus * 0.1}");
        Console.WriteLine($"Підсумкова оцінка: {finalMark}");
    }
}
