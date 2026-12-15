using Dz11.Lab14.Classes;
using System.Reflection;

namespace Dz11.Lab14;

class Program
{
    static void Main()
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
}
