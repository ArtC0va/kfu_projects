using GeneralMethods;

namespace Homework10.task1.Demos;

public static class BookSortDemo
{
    public static void Run()
    {
        int count = InputMethods.ReadValue<int>(
            "Введите количество книг (от 1 до 10):",
            int.TryParse,
            number => number >= 1 && number <= 10,
            "Введите число от 1 до 10.");

        Book[] books = new Book[count];

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Книга {i + 1}:");
            string title = InputMethods.ReadString("Введите название:");
            string author = InputMethods.ReadString("Введите автора:");
            string publisher = InputMethods.ReadString("Введите издательство:");
            books[i] = new Book(title, author, publisher);
        }

        BookContainer container = new BookContainer(books);

        Console.WriteLine();
        Console.WriteLine("Книги до сортировки:");
        container.Print();

        SortField field = InputMethods.ReadEnum<SortField>("Выберите поле для сортировки:");

        BookComparison comparison = field switch
        {
            SortField.Title => new BookComparison(BookComparers.CompareByTitle),
            SortField.Author => new BookComparison(BookComparers.CompareByAuthor),
            _ => new BookComparison(BookComparers.CompareByPublisher)
        };

        container.Sort(comparison);

        Console.WriteLine();
        Console.WriteLine($"Книги после сортировки по полю {field}:");
        container.Print();
    }
}