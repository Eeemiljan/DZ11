using Dz11.Lab13.Classes;
using Dz11.Lab13.Models;

namespace Dz11.Lab13;

class Program
{
    static void Main()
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
}
