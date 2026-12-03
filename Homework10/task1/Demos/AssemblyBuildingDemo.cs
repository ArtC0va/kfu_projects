using System.Reflection;
using BuildingLibrary;
using GeneralMethods;

namespace Homework10.task1.Demos;

public static class AssemblyBuildingDemo
{
    public static void Run()
    {
        double height = InputHelper.ReadPositiveDouble("Введите высоту здания (м):");
        int floors = InputHelper.ReadPositiveInt("Введите количество этажей:");

        Building building = Creator.CreateBuild(height, floors);

        Assembly buildingAssembly = typeof(Building).Assembly;
        Console.WriteLine();
        Console.WriteLine($"Сборка со зданиями: {buildingAssembly.GetName().Name}");
        Console.WriteLine($"Сборка тестового примера: {Assembly.GetExecutingAssembly().GetName().Name}");
        Console.WriteLine("Типы в сборке зданий:");

        foreach (Type type in buildingAssembly.GetTypes())
        {
            Console.WriteLine($" - {type.FullName}");
        }

        Console.WriteLine();
        Console.WriteLine(building);

        int numberToRemove = InputMethods.ReadValue<int>(
            $"Введите номер здания для удаления (созданное сейчас имеет номер {building.Number}):",
            int.TryParse,
            null,
            "Введите целое число.");

        bool isRemoved = Creator.RemoveBuild(numberToRemove);
        Console.WriteLine(isRemoved ? "Здание удалено." : "Здание с таким номером не найдено.");
        Console.WriteLine($"Осталось зданий: {Creator.Count}");
    }
}