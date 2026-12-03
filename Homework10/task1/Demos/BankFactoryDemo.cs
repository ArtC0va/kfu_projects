using BankLibrary;
using GeneralMethods;

namespace Homework10.task1.Demos;

public static class BankFactoryDemo
{
    public static void Run()
    {
        decimal balance = InputHelper.ReadNonNegativeDecimal("Введите начальный баланс:");
        AccountType type = InputMethods.ReadEnum<AccountType>("Выберите тип счёта:");

        BankAccountFactory factory = new BankAccountFactory();

        long[] createdNumbers =
        {
            factory.CreateAccount(),
            factory.CreateAccount(balance),
            factory.CreateAccount(type),
            factory.CreateAccount(balance, type)
        };

        Console.WriteLine();
        Console.WriteLine($"Создано счетов: {factory.Count}");
        Console.WriteLine($"Номера созданных счетов: {string.Join(", ", createdNumbers)}");
        PrintAccounts(factory);

        long numberToClose = InputMethods.ReadValue<long>(
            "Введите номер счёта для закрытия:",
            long.TryParse,
            null,
            "Введите целое число.");

        bool isClosed = factory.CloseAccount(numberToClose);
        Console.WriteLine(isClosed ? "Счёт закрыт." : "Счёт с таким номером не найден.");

        bool isClosedAgain = factory.CloseAccount(numberToClose);
        Console.WriteLine(isClosedAgain ? "Счёт закрыт повторно." : "Повторное закрытие невозможно: счёта уже нет.");

        Console.WriteLine($"Осталось счетов: {factory.Count}");
        PrintAccounts(factory);
    }

    private static void PrintAccounts(BankAccountFactory factory)
    {
        foreach (long number in factory.GetNumbers())
        {
            Console.WriteLine(factory.GetAccount(number));
        }
    }
}