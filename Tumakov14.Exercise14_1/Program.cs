using System;
using System.Text;
using Tumakov13.Exercise13_1;

namespace Tumakov14.Exercise14_1
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Упражнение 14.1. Условный атрибут Conditional и метод DumpToScreen");
            Console.WriteLine("Описание: в класс BankAccount добавлен метод DumpToScreen с атрибутом [Conditional(\"DEBUG_ACCOUNT\")]; вызов метода выполняется только при заданном символе условной компиляции DEBUG_ACCOUNT.");
            Console.WriteLine("Действий не требуется — программа работает сама.");
            Console.WriteLine();

            BankAccount account = new BankAccount("Иванов Иван", 1500m, BankAccountType.Deposit);
            account.Deposit(500m);
            account.Withdraw(200m);

            Console.WriteLine("Счёт перед вызовом DumpToScreen:");
            Console.WriteLine("  " + account);
            Console.WriteLine();

#if DEBUG_ACCOUNT
            Console.WriteLine("Символ DEBUG_ACCOUNT определён, поэтому вызов DumpToScreen выполняется:");
#else
            Console.WriteLine("Символ DEBUG_ACCOUNT не определён, поэтому вызов DumpToScreen исключён компилятором:");
#endif
            account.DumpToScreen();
            Console.WriteLine("Строка после вызова DumpToScreen.");
        }
    }
}
