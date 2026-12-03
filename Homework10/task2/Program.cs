using Homework10.task2.Enums;
using Homework10.task2.Models;
using Homework10.task2.Services;
using GeneralMethods;
using System.Globalization;


namespace Homework10.task2;

static class Program
{
    private const int RecentEventsCount = 3;

    public static void Main()
    {
         bool isExitSelected = false;

        while (!isExitSelected)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Задача 1 (розыгрыш студентов на мероприятие)");
            Console.WriteLine("2 - Задача 2 (хобби и реакция на событие)");
            Console.WriteLine("0 - Выход");

            int choice = InputMethods.ReadValue<int>(
                "Введите номер пункта меню:",
                int.TryParse,
                number => number >= 0 && number <= 2,
                "Введите число от 0 до 2.");

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
                    break;
                default:
                    isExitSelected = true;
                    break;
            }
        }
    }

    private static void Task1()
    {
    string studentsPath = Path.Combine(AppContext.BaseDirectory, "Data", "students.txt");
        string eventsPath = Path.Combine(AppContext.BaseDirectory, "Data", "events.txt");

        if (!File.Exists(studentsPath))
        {
            Console.WriteLine($"Файл со студентами не найден: {studentsPath}");
            return;
        }

        List<Student> students = StudentFileService.Load(studentsPath);
        HashSet<string> groups = new HashSet<string>();

        foreach (Student student in students)
        {
            groups.Add(student.Group);
        }

        Console.WriteLine($"Загружено студентов: {students.Count}, групп: {groups.Count}");

        if (groups.Count < 2)
        {
            Console.WriteLine("Розыгрыш возможен, только если есть минимум две группы.");
            return;
        }

        string eventName = InputMethods.ReadString("Введите название мероприятия:");
        DateTime date = InputMethods.ReadValue<DateTime>(
            "Введите дату розыгрыша (дд.мм.гггг):",
            TryParseDate,
            null,
            "Введите дату в формате дд.мм.гггг.");
        int perGroup = InputMethods.ReadValue<int>(
            "Сколько человек нужно от каждой группы:",
            int.TryParse,
            number => number > 0,
            "Введите положительное число.");
        string wishes = InputMethods.ReadString("Введите ФИО желающих участвовать через ';' (или '-', если таких нет):");

        HashSet<string> volunteers = ParseVolunteers(wishes, students);

        List<Event> history = EventFileService.LoadHistory(eventsPath);
        HashSet<string> recentNames = EventFileService.GetRecentParticipants(history, RecentEventsCount);

        Random random = new Random();
        List<Student> participants = LotteryService.Draw(students, recentNames, volunteers, perGroup, random);

        EventFileService.WriteEventHeader(eventsPath, eventName, date, perGroup);
        EventFileService.AppendParticipants(eventsPath, participants);

        Console.WriteLine();
        Console.WriteLine($"Мероприятие «{eventName}» на {date:dd.MM.yyyy}. Участники ({participants.Count}):");

        foreach (Student participant in participants)
        {
            Console.WriteLine($" - {participant.FullName}, группа {participant.Group}");
        }

        Console.WriteLine($"Данные записаны в файл: {eventsPath}");
    }

    private static HashSet<string> ParseVolunteers(string wishes, List<Student> students)
    {
        HashSet<string> volunteers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (wishes == "-")
        {
            return volunteers;
        }

        string[] names = wishes.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (string name in names)
        {
            bool isFound = false;

            foreach (Student student in students)
            {
                if (string.Equals(student.FullName, name, StringComparison.OrdinalIgnoreCase))
                {
                    volunteers.Add(student.FullName);
                    isFound = true;
                }
            }

            if (!isFound)
            {
                Console.WriteLine($"Студент не найден и будет пропущен: {name}");
            }
        }

        return volunteers;
    }

    private static bool TryParseDate(string? input, out DateTime date)
    {
        return DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }

    private static void Task2()
    {
        EventTracker tracker = new EventTracker();
        tracker.Subscribe(new Person("Анна", Hobby.Series, "Бросаю все дела: «{0}»! Уже заварила чай и готова смотреть."));
        tracker.Subscribe(new Person("Максим", Hobby.Music, "Срочно беру билеты: «{0}»!"));
        tracker.Subscribe(new Person("Дмитрий", Hobby.Games, "Собираю друзей у экрана: «{0}»!"));
        tracker.Subscribe(new Person("Ольга", Hobby.Sport, "Включаю трансляцию и надеваю форму болельщика: «{0}»!"));
        tracker.Subscribe(new Person("Сергей", Hobby.Books, "Бегу в магазин за новинкой: «{0}»!"));

        HobbyEvent[] events =
        {
            new HobbyEvent("Выход нового сезона любимого сериала", Hobby.Series),
            new HobbyEvent("Концерт любимой группы в городе", Hobby.Music),
            new HobbyEvent("Финал киберспортивного турнира", Hobby.Games),
            new HobbyEvent("Финал чемпионата по футболу", Hobby.Sport),
            new HobbyEvent("Выход новой книги любимого автора", Hobby.Books),
            new HobbyEvent("Большая распродажа в магазинах", Hobby.Shopping)
        };

        bool isFinished = false;

        while (!isFinished)
        {
            Console.WriteLine();
            Console.WriteLine("События:");

            for (int i = 0; i < events.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {events[i].Title}");
            }

            int choice = InputMethods.ReadValue<int>(
                "Введите номер события:",
                int.TryParse,
                number => number >= 1 && number <= events.Length,
                $"Введите число от 1 до {events.Length}.");

            HobbyEvent selectedEvent = events[choice - 1];
            List<string> reactions = tracker.Publish(selectedEvent);

            Console.WriteLine();
            Console.WriteLine($"Событие: {selectedEvent.Title}");

            if (reactions.Count == 0)
            {
                Console.WriteLine("Это событие никого не заинтересовало.");
            }
            else
            {
                foreach (string reaction in reactions)
                {
                    Console.WriteLine(reaction);
                }
            }

            int next = InputMethods.ReadValue<int>(
                "Введите 1, чтобы выбрать ещё одно событие, или 0 для выхода:",
                int.TryParse,
                number => number == 0 || number == 1,
                "Введите 0 или 1.");

            isFinished = next == 0;
        }
    }
}