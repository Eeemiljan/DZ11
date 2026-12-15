using Dz11.Lab13.Classes;
using Dz11.Lab13.Models;

namespace Dz11.Lab14;

class Program
{
    static void Main()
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
}
