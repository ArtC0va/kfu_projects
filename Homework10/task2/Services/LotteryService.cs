using Homework10.task2.Models;

namespace Homework10.task2.Services;

public static class LotteryService
{
    private const double RecentWeight = 1.0;
    private const double IdleWeight = 3.0;

    public static List<Student> Draw(
        List<Student> students,
        HashSet<string> recentNames,
        HashSet<string> volunteerNames,
        int perGroup,
        Random random)
    {
        List<string> groups = new List<string>();

        foreach (Student student in students)
        {
            if (!groups.Contains(student.Group))
            {
                groups.Add(student.Group);
            }
        }

        List<Student> selected = new List<Student>();
        HashSet<string> selectedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string group in groups)
        {
            List<Student> candidates = new List<Student>();

            foreach (Student student in students)
            {
                if (student.Group == group && !selectedNames.Contains(student.FullName))
                {
                    candidates.Add(student);
                }
            }

            List<Student> groupSelected = new List<Student>();

            foreach (Student candidate in candidates)
            {
                if (groupSelected.Count < perGroup && volunteerNames.Contains(candidate.FullName))
                {
                    groupSelected.Add(candidate);
                }
            }

            foreach (Student chosen in groupSelected)
            {
                candidates.Remove(chosen);
            }

            while (groupSelected.Count < perGroup && candidates.Count > 0)
            {
                Student picked = PickWeighted(candidates, recentNames, random);
                groupSelected.Add(picked);
                candidates.Remove(picked);
            }

            foreach (Student chosen in groupSelected)
            {
                selected.Add(chosen);
                selectedNames.Add(chosen.FullName);
            }
        }

        return selected;
    }

    private static Student PickWeighted(List<Student> candidates, HashSet<string> recentNames, Random random)
    {
        double total = 0;

        foreach (Student candidate in candidates)
        {
            total += GetWeight(candidate, recentNames);
        }

        double point = random.NextDouble() * total;
        double sum = 0;

        foreach (Student candidate in candidates)
        {
            sum += GetWeight(candidate, recentNames);

            if (point < sum)
            {
                return candidate;
            }
        }

        return candidates[candidates.Count - 1];
    }

    private static double GetWeight(Student student, HashSet<string> recentNames)
    {
        return recentNames.Contains(student.FullName) ? RecentWeight : IdleWeight;
    }
}