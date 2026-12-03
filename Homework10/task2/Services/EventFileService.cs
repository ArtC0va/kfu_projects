using Homework10.task2.Models;

namespace Homework10.task2.Services;

public static class EventFileService
{
    private const string EventPrefix = "Event: ";

    public static List<Event> LoadHistory(string path)
    {
        List<Event> records = new List<Event>();

        if (!File.Exists(path))
        {
            return records;
        }

        Event? current = null;

        foreach (string line in File.ReadAllLines(path))
        {
            if (line.StartsWith(EventPrefix))
            {
                current = new Event(line.Substring(EventPrefix.Length).Trim());
                records.Add(current);
            }
            else if (current != null && line.Contains(';'))
            {
                current.Participants.Add(line.Split(';')[0].Trim());
            }
        }

        return records;
    }
    public static HashSet<string> GetRecentParticipants(List<Event> history, int eventsCount)
    {
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int start = Math.Max(0, history.Count - eventsCount);

        for (int i = start; i < history.Count; i++)
        {
            foreach (string name in history[i].Participants)
            {
                names.Add(name);
            }
        }

        return names;
    }

    public static void WriteEventHeader(string path, string name, DateTime date, int perGroup)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        string[] lines =
        {
            $"{EventPrefix} {name}",
            $"Draw date: {date:dd.MM.yyyy}",
            $"From each group: {perGroup}",
            "Participants:"
        };

        File.AppendAllLines(path, lines);
    }

    public static void AppendParticipants(string path, List<Student> participants)
    {
        List<string> lines = new List<string>();

        foreach (Student student in participants)
        {
            lines.Add($"{student.FullName};{student.Group}");
        }

        lines.Add("---");
        File.AppendAllLines(path, lines);
    }
}