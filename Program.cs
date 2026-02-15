using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=========================================");
            Console.WriteLine("    ЛАБОРАТОРНАЯ РАБОТА №4");
            Console.WriteLine("    Множества, даты, кортежи");
            Console.WriteLine("=========================================");
            Console.WriteLine("1  - Проверка валидности даты");
            Console.WriteLine("2  - Дни между датами");
            Console.WriteLine("3  - Часы между датами");
            Console.WriteLine("4 - Минуты между датами");
            Console.WriteLine("5  - День программиста");
            Console.WriteLine("6  - День недели по номеру дня");
            Console.WriteLine("7  - Счётчик до экзамена");
            Console.WriteLine("8  - Завтрашняя дата");
            Console.WriteLine("9 - Дни до дня рождения");
            Console.WriteLine("10- Секунды с начала суток");
            Console.WriteLine("11 - Ближайшая дата к сегодня");
            Console.WriteLine("12 - Статистика по месяцам");
            Console.WriteLine("13 - Самый популярный месяц");
            Console.WriteLine("14 - Пятница 13-е");
            Console.WriteLine("15 - Кассы вокзала");
            Console.WriteLine("16 - Количество выходных в году");
            Console.WriteLine("0  - Выход");
            Console.WriteLine("=========================================");
            Console.Write("Выберите задачу: ");
            
            string choice = Console.ReadLine();
            Console.Clear();
            
            switch (choice)
            {
                case "1": DateValidation.Run(); break;
                case "2": DaysBetweenDates.Run(); break;
                case "3": HoursBetweenDates.Run(); break;
                case "4": MinutesBetweenDates.Run(); break;
                case "5": ProgrammersDay.Run(); break;
                case "6": DayOfYear.Run(); break;
                case "7": ExamCountdown.Run(); break;
                case "8": Tomorrow.Run(); break;
                case "9": BirthdayCountdown.Run(); break;
                case "10": SecondsSinceMidnight.Run(); break;
                case "11": NearestDate.Run(); break;
                case "12": BirthdayMonths.Run(); break;
                case "13": PopularMonth.Run(); break;
                case "14": Friday13th.Run(); break;
                case "15": TicketWindows.Run(); break;
                case "16": WeekendsCount.Run(); break;
                case "0": return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
            
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}