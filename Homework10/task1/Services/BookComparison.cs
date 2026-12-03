namespace Homework10.task1.Services;

public static class BookComparers
{
    public static int CompareByTitle(Book first, Book second)
    {
        return string.Compare(first.Title, second.Title, StringComparison.CurrentCultureIgnoreCase);
    }

    public static int CompareByAuthor(Book first, Book second)
    {
        return string.Compare(first.Author, second.Author, StringComparison.CurrentCultureIgnoreCase);
    }

    public static int CompareByPublisher(Book first, Book second)
    {
        return string.Compare(first.Publisher, second.Publisher, StringComparison.CurrentCultureIgnoreCase);
    }
}