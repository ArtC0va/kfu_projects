using BuildingLibrary;
using GeneralMethods;

namespace Homework10.task1.Demos;

public static class CreatorDemo
{
    public static void Run()
    {
        double height = InputHelper.ReadPositiveDouble("Введите высоту здания (м):");
        int floors = InputHelper.ReadPositiveInt("Введите количество этажей:");
        int apartments = InputHelper.ReadPositiveInt("Введите количество квартир:");
        int entrances = InputHelper.ReadPositiveInt("Введите количество подъездов:");

        Building[] buildings =
        {
            Creator.CreateBuild(),
            Creator.CreateBuild(height),
            Creator.CreateBuild(height, floors),
            Creator.CreateBuild(height, floors, apartments, entrances)
        };

        Console.WriteLine();
        Console.WriteLine($"Создано зданий: {Creator.Count}");

        foreach (Building building in buildings)
        {
            Console.WriteLine(building);
        }

        int numberToRemove = InputMethods.ReadValue<int>(
            "Введите номер здания для удаления:",
            int.TryParse,
            null,
            "Введите целое число.");

        bool isRemoved = Creator.RemoveBuild(numberToRemove);
        Console.WriteLine(isRemoved ? "Здание удалено." : "Здание с таким номером не найдено.");
        Console.WriteLine($"Осталось зданий: {Creator.Count}");
    }
}