using System.Reflection;
using Dz11.Lab13.Classes;
using Dz11.Lab13.Models;
using Dz11.Lab14.Classes;

namespace Dz11.Lab14;

class Program
{
    static void Main()
    {
        Exercise14_1();
        Console.WriteLine();
        Exercise14_2();
        Console.WriteLine();
        Homework14_1();
    }

    static void Exercise14_1()
    {
        Console.WriteLine("Упражнение 14.1. Условный вывод сведений о счёте. Ввод не требуется.");

        BankAccount account = new BankAccount("Мария", 500m, BankAccountType.Current);
        account.Deposit(150m);

#if DEBUG_ACCOUNT
        Console.WriteLine("Символ DEBUG_ACCOUNT задан. Печатаем детали счёта.");
#else
        Console.WriteLine("Символ DEBUG_ACCOUNT не задан. Детали счёта скрыты.");
#endif
        account.DumpToScreen();
    }

    static void Exercise14_2()
    {
        Console.WriteLine("Упражнение 14.2. Атрибут разработчика класса дробей. Ввод не требуется.");

        Rational first = new Rational(1, 2);
        Rational second = new Rational(1, 3);
        Console.WriteLine($"{first} + {second} = {first + second}");

        foreach (DeveloperInfoAttribute info in typeof(Rational).GetCustomAttributes<DeveloperInfoAttribute>())
        {
            Console.WriteLine($"Разработчик класса Rational: {info.Name}");
            if (info.DevelopmentDate != null)
            {
                Console.WriteLine($"Дата разработки: {info.DevelopmentDate}");
            }
        }
    }

    static void Homework14_1()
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
