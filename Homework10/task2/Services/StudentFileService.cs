using Homework10.task2.Models;

namespace Homework10.task2.Services;

public static class StudentFileService
{
    public static List<Student> Load(string path)
    {
        List<Student> students = new List<Student>();
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            string[] parts = line.Split(';');

            if (parts.Length == 2)
            {
                students.Add(
                    new Student(parts[0].Trim(),
                    parts[1].Trim()));
            }
        }

        return students;
    }
}