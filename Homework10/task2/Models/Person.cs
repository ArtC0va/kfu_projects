using Homework10.task2.Enums;

namespace Homework10.task2.Models;

public class Person
{
    private readonly string _reactionTemplate;

    public string Name { get; }

    public Hobby Hobby { get; }

    public Person(string name, Hobby hobby, string reactionTemplate)
    {
        Name = name;
        Hobby = hobby;
        _reactionTemplate = reactionTemplate;
    }

    public bool IsInterestedIn(HobbyEvent hobbyEvent)
    {
        return hobbyEvent.Hobby == Hobby;
    }

    public string GetReaction(HobbyEvent hobbyEvent)
    {
        return $"{Name} ({Hobby}): {string.Format(_reactionTemplate, hobbyEvent.Title)}";
    }
}