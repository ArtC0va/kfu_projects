using System.Reflection;
using BankLibrary;

namespace Homework10.task1.Demos;

public static class AssemblyBankDemo
{
    public static void Run()
    {
        decimal startBalance = InputHelper.ReadNonNegativeDecimal("Введите начальный баланс:");
        decimal depositAmount = InputHelper.ReadPositiveDecimal("Введите сумму пополнения:");
        decimal withdrawAmount = InputHelper.ReadPositiveDecimal("Введите сумму снятия:");

        BankAccountFactory factory = new BankAccountFactory();
        long number = factory.CreateAccount(startBalance, AccountType.Current);
        BankAccount? account = factory.GetAccount(number);

        if (account is null)
        {
            Console.WriteLine("Счёт не найден.");
            return;
        }

        Console.WriteLine();
        Assembly bankAssembly = typeof(BankAccount).Assembly;
        Console.WriteLine($"Сборка с банковскими классами: {bankAssembly.GetName().Name}");
        Console.WriteLine($"Сборка тестового примера: {Assembly.GetExecutingAssembly().GetName().Name}");
        Console.WriteLine("Типы в сборке банка:");

        foreach (Type type in bankAssembly.GetTypes())
        {
            Console.WriteLine($" - {type.FullName}");
        }

        Console.WriteLine();
        Console.WriteLine(account);

        account.Deposit(depositAmount);
        Console.WriteLine($"После пополнения: {account}");

        bool isWithdrawn = account.Withdraw(withdrawAmount);
        Console.WriteLine(isWithdrawn
            ? $"После снятия: {account}"
            : "Снятие невозможно: недостаточно средств.");

        factory.CloseAccount(number);
        Console.WriteLine($"Счёт закрыт, осталось счетов: {factory.Count}");
    }
}