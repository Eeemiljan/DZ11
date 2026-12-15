using Dz11.Lab13.Models;

namespace Dz11.Lab13;

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 13.1. Свойства здания. Ввод не требуется.");

        Building building = new Building(30, 10, 80, 2);

        Console.WriteLine($"Номер здания: {building.Number}");
        Console.WriteLine($"Этажей: {building.Floors}, квартир: {building.Apartments}, подъездов: {building.Entrances}");
        Console.WriteLine($"Высота этажа до изменения: {building.FloorHeight} м.");

        building.Height = 40;

        Console.WriteLine($"Новая высота здания: {building.Height} м.");
        Console.WriteLine($"Высота этажа после изменения: {building.FloorHeight} м.");
        Console.WriteLine($"Квартир в подъезде: {building.ApartmentsPerEntrance}.");
        Console.WriteLine($"Квартир на этаже одного подъезда: {building.ApartmentsPerFloor}.");

        try
        {
            building.Floors = 0;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine($"Ноль этажей задать нельзя. Число этажей осталось прежним: {building.Floors}.");
        }
    }
}
