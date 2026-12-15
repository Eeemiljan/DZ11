using Dz11.Lab13.Classes;
using Dz11.Lab13.Interfaces;
using Dz11.Lab13.Models;

namespace Dz11.Lab13;

class Program
{
    static void Main()
    {
        Exercise13_1();
        Console.WriteLine();
        Exercise13_2();
        Console.WriteLine();
        Homework13_1();
        Console.WriteLine();
        Homework13_2();
    }

    static void Exercise13_1()
    {
        Console.WriteLine("Упражнение 13.1. Свойства счёта и операции. Ввод не требуется.");

        BankAccount account = new BankAccount("Алексей", 500m, BankAccountType.Current);

        Console.WriteLine($"Номер счёта: {account.Number}");
        Console.WriteLine($"Тип счёта: {account.Type}");
        Console.WriteLine($"Держатель до изменения: {account.Holder}");

        account.Holder = "Мария";
        Console.WriteLine($"Держатель после изменения: {account.Holder}");

        BankTransaction transaction = new BankTransaction(150m);
        Console.WriteLine($"Сумма операции: {transaction.Amount:F2}");
        Console.WriteLine($"Время операции: {transaction.Time:dd.MM.yyyy HH:mm:ss}");
    }

    static void Exercise13_2()
    {
        Console.WriteLine("Упражнение 13.2. Индексатор истории операций. Ввод не требуется.");

        BankAccount account = new BankAccount("Мария", 500m, BankAccountType.Savings);
        account.Deposit(150m);
        account.Withdraw(50m);

        for (int i = 0; i < account.TransactionCount; i++)
        {
            BankTransaction transaction = account[i];
            Console.WriteLine($"Индекс {i}: {transaction.Amount:+0.00;-0.00} в {transaction.Time:HH:mm:ss}");
        }

        Console.WriteLine($"Баланс после операций: {account.Balance:F2}");
    }

    static void Homework13_1()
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

    static void Homework13_2()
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
