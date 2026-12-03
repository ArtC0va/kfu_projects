namespace Homework10.task2.Models;

public class EventTracker
{
    private readonly List<Person> _subscribers = new List<Person>();

    public void Subscribe(Person person)
    {
        _subscribers.Add(person);
    }

    public List<string> Publish(HobbyEvent hobbyEvent)
    {
        List<string> reactions = new List<string>();

        foreach (Person person in _subscribers)
        {
            if (person.IsInterestedIn(hobbyEvent))
            {
                reactions.Add(person.GetReaction(hobbyEvent));
            }
        }

        return reactions;
    }
}