namespace Dz11.Lab13.Models;

public class BankTransaction
{
    public DateTime Time { get; }
    public decimal Amount { get; }

    public BankTransaction(decimal amount)
    {
        Time = DateTime.Now;
        Amount = amount;
    }
}
