using BankLibrary;
using GeneralMethods;

namespace Homework10.task1.Demos;

public static class BankAccountOperatorsDemo
{
    public static void Run()
    {
        decimal balance = InputMethods.ReadValue<decimal>(
            "Введите баланс:",
            decimal.TryParse,
            value => value >= 0,
            "Введите неотрицательное число.");
        AccountType type = InputMethods.ReadEnum<AccountType>("Выберите тип счёта:");
        decimal depositAmount = InputMethods.ReadValue<decimal>(
            "Введите сумму пополнения копии:",
            decimal.TryParse,
            value => value > 0,
            "Введите положительное число.");

        BankAccountFactory factory = new BankAccountFactory();
        BankAccount? first = factory.GetAccount(factory.CreateAccount(balance, type));
        BankAccount? second = factory.GetAccount(factory.CreateAccount(balance, type));

        if (first is null || second is null)
        {
            Console.WriteLine("Не удалось создать счета.");
            return;
        }

        BankAccount copy = first.Clone();

        Console.WriteLine();
        Console.WriteLine($"Первый счёт: {first}");
        Console.WriteLine($"Второй счёт (те же баланс и тип, другой номер): {second}");
        Console.WriteLine($"Копия первого: {copy}");

        Console.WriteLine();
        Console.WriteLine($"первый == копия: {first == copy}");
        Console.WriteLine($"первый != копия: {first != copy}");
        Console.WriteLine($"первый == второй: {first == second}");
        Console.WriteLine($"первый.Equals(копия): {first.Equals(copy)}");
        Console.WriteLine($"Хеш первого: {first.GetHashCode()}, хеш копии: {copy.GetHashCode()}");

        copy.Deposit(depositAmount);

        Console.WriteLine();
        Console.WriteLine($"После пополнения копии: {copy}");
        Console.WriteLine($"первый == копия: {first == copy}");
        Console.WriteLine($"первый != копия: {first != copy}");
    }
}