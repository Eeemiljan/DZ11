using Dz11.Lab13.Classes;
using Dz11.Lab13.Interfaces;
using Dz11.Lab13.Models;

namespace Dz11.Lab13;

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 13.2. Поиск здания по номеру. Ввод не требуется.");

        IBuildingCollection buildings = new BuildingCollection();
        Building first = new Building(30, 10, 80, 2);
        Building second = new Building(15, 5, 40, 2);
        buildings.Add(first);
        buildings.Add(second);

        Building? found = buildings[second.Number];
        if (found != null)
        {
            Console.WriteLine($"Здание № {found.Number} найдено. Высота: {found.Height} м.");
        }

        if (buildings[999] == null)
        {
            Console.WriteLine("Здание № 999 не найдено.");
        }
    }
}
