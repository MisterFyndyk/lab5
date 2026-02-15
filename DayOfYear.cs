using System;
using System.Globalization;

public static class DayOfYear
{
    public static void Run()
    {
        Console.WriteLine("=== День недели по номеру дня ===\n");
        Console.Write("Введите год: ");
        int year = int.Parse(Console.ReadLine());
        
        Console.Write("Введите номер дня (1-365): ");
        int dayNumber = int.Parse(Console.ReadLine());
        
        DateTime date = new DateTime(year, 1, 1).AddDays(dayNumber - 1);
        
        Console.WriteLine($"\nДата: {date:dd.MM.yyyy}");
        Console.WriteLine($"День недели: {date:dddd} (ru-RU)");
        
        // Номер дня недели (1-пн, 7-вс)
        int dayOfWeek = ((int)date.DayOfWeek + 6) % 7 + 1;
        Console.WriteLine($"Номер дня недели: {dayOfWeek}");
    }
}