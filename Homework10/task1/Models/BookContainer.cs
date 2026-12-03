namespace Homework10.task1.Models;

public class BookContainer
{
    private readonly Book[] _books;

    public BookContainer(Book[] books)
    {
        _books = new Book[books.Length];
        Array.Copy(books, _books, books.Length);
    }

    public void Sort(BookComparison comparison)
    {
        for (int i = 0; i < _books.Length - 1; i++)
        {
            for (int j = 0; j < _books.Length - 1 - i; j++)
            {
                if (comparison(_books[j], _books[j + 1]) > 0)
                {
                    Book temp = _books[j];
                    _books[j] = _books[j + 1];
                    _books[j + 1] = temp;
                }
            }
        }
    }

    public void Print()
    {
        for (int i = 0; i < _books.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {_books[i]}");
        }
    }
}