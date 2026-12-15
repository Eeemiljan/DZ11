using Dz11.Lab13.Classes;
using Dz11.Lab13.Models;

namespace Dz11.Lab13;

class Program
{
    static void Main()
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
}
