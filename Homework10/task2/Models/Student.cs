namespace Homework10.task2.Models;

public class Student
{
    public string FullName { get; }
    public string Group { get; }

    public Student (string fullName, string group)
    {
        FullName = fullName;
        Group = group;
    }

}