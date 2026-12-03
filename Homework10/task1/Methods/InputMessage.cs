using GeneralMethods;

namespace Homework10.task1.Methods;

public static class InputHelper
{
    public static double ReadPositiveDouble(string message)
    {
        return InputMethods.ReadValue<double>(message, double.TryParse, value => value > 0, "Введите положительное число.");
    }

    public static int ReadPositiveInt(string message)
    {
        return InputMethods.ReadValue<int>(message, int.TryParse, value => value > 0, "Введите положительное целое число.");
    }

    public static decimal ReadPositiveDecimal(string message)
    {
        return InputMethods.ReadValue<decimal>(message, decimal.TryParse, value => value > 0, "Введите положительное число.");
    }

    public static decimal ReadNonNegativeDecimal(string message)
    {
        return InputMethods.ReadValue<decimal>(message, decimal.TryParse, value => value >= 0, "Введите неотрицательное число.");
    }
}