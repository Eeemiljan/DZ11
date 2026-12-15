using Dz11.Lab13.Classes;
using Dz11.Lab13.Models;
using System.Reflection;

namespace Dz11.Lab14;

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 14.1. Атрибут разработчика здания. Ввод не требуется.");

        BuildingDeveloperAttribute? info = typeof(Building).GetCustomAttribute<BuildingDeveloperAttribute>();
        if (info != null)
        {
            Console.WriteLine($"Разработчик класса Building: {info.Name}");
            Console.WriteLine($"Организация: {info.Organization}");
        }
    }
}
