using GeneralMethods;

namespace Homework10.task1.Demos;

public static class ComplexDemo
{
    public static void Run()
    {
        ComplexNumber first = ReadComplex("первого");
        ComplexNumber second = ReadComplex("второго");

        Console.WriteLine();
        Console.WriteLine($"z1 = {first}");
        Console.WriteLine($"z2 = {second}");
        Console.WriteLine($"z1 + z2 = {first + second}");
        Console.WriteLine($"z1 - z2 = {first - second}");
        Console.WriteLine($"z1 * z2 = {first * second}");
        Console.WriteLine($"z1 == z2: {first == second}");
        Console.WriteLine($"z1 != z2: {first != second}");
        Console.WriteLine($"z1.Equals(z2): {first.Equals(second)}");
    }

    private static ComplexNumber ReadComplex(string title)
    {
        double real = InputMethods.ReadValue<double>(
            $"Введите вещественную часть {title} числа:",
            double.TryParse,
            null,
            "Введите число.");

        double imaginary = InputMethods.ReadValue<double>(
            $"Введите мнимую часть {title} числа:",
            double.TryParse,
            null,
            "Введите число.");

        return new ComplexNumber(real, imaginary);
    }
}