using System.Diagnostics;
using Dz11.Lab13.Models;

namespace Dz11.Lab13.Classes;

public class BankAccount
{
    private static int lastNumber = 1000;
    private readonly List<BankTransaction> transactions = new List<BankTransaction>();

    public int Number { get; }
    public BankAccountType Type { get; }
    public string Holder { get; set; }
    public decimal Balance { get; private set; }
    public int TransactionCount
    {
        get { return transactions.Count; }
    }

    public BankAccount(string holder, decimal balance, BankAccountType type)
    {
        if (balance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(balance), "Баланс должен быть неотрицательным.");
        }

        lastNumber++;
        Number = lastNumber;
        Holder = holder;
        Balance = balance;
        Type = type;
    }

    public bool Deposit(decimal amount)
    {
        if (amount <= 0 || amount > decimal.MaxValue - Balance)
        {
            return false;
        }

        Balance += amount;
        transactions.Add(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }

        Balance -= amount;
        transactions.Add(new BankTransaction(-amount));
        return true;
    }

    public BankTransaction this[int index]
    {
        get { return transactions[index]; }
    }

    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine($"Номер счёта: {Number}");
        Console.WriteLine($"Держатель: {Holder}");
        Console.WriteLine($"Тип счёта: {Type}");
        Console.WriteLine($"Баланс: {Balance:F2}");
        Console.WriteLine($"Число операций: {TransactionCount}");
    }
}
