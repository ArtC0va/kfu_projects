using GeneralMethods;

namespace Homework10.task1.Demos;

public static class RationalDemo
{
    public static void Run()
    {
        Rational first = ReadRational("первой", false);
        Rational second = ReadRational("второй", true);

        Console.WriteLine();
        Console.WriteLine($"a = {first}, b = {second}");
        Console.WriteLine($"a + b = {first + second}");
        Console.WriteLine($"a - b = {first - second}");
        Console.WriteLine($"a * b = {first * second}");
        Console.WriteLine($"a / b = {first / second}");
        Console.WriteLine($"a % b = {first % second}");

        Console.WriteLine();
        Console.WriteLine($"a == b: {first == second}");
        Console.WriteLine($"a != b: {first != second}");
        Console.WriteLine($"a.Equals(b): {first.Equals(second)}");
        Console.WriteLine($"a < b: {first < second}");
        Console.WriteLine($"a > b: {first > second}");
        Console.WriteLine($"a <= b: {first <= second}");
        Console.WriteLine($"a >= b: {first >= second}");

        Rational incremented = first;
        incremented++;
        Rational decremented = first;
        decremented--;

        Console.WriteLine();
        Console.WriteLine($"a++ даёт {incremented}");
        Console.WriteLine($"a-- даёт {decremented}");

        float asFloat = first;
        int asInt = (int)first;
        Rational fromInt = 5;
        Rational fromFloat = (Rational)0.75f;

        Console.WriteLine();
        Console.WriteLine($"a как float: {asFloat}");
        Console.WriteLine($"a как int (целая часть): {asInt}");
        Console.WriteLine($"int 5 как дробь: {fromInt}");
        Console.WriteLine($"float 0,75 как дробь: {fromFloat}");
    }

    private static Rational ReadRational(string title, bool isNumeratorNonZero)
    {
        int numerator = InputMethods.ReadValue<int>(
            $"Введите числитель {title} дроби:",
            int.TryParse,
            number => !isNumeratorNonZero || number != 0,
            "Числитель второй дроби не может быть равен 0.");

        int denominator = InputMethods.ReadValue<int>(
            $"Введите знаменатель {title} дроби:",
            int.TryParse,
            number => number != 0,
            "Знаменатель не может быть равен нулю.");

        return new Rational(numerator, denominator);
    }
}