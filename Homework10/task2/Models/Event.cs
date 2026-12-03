namespace Homework10.task2.Models;

public class Event
{
    public string Name { get; }

    public List<string> Participants { get; } = new List<string>();

    public Event(string name)
    {
        Name = name;
    }
}