using Homework10.task2.Enums;

namespace Homework10.task2.Models;

public class HobbyEvent
{
    public string Title { get; }

    public Hobby Hobby { get; }

    public HobbyEvent(string title, Hobby hobby)
    {
        Title = title;
        Hobby = hobby;
    }
}